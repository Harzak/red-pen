namespace redpen.core.Services;

internal sealed class OllamaChatHostHealthChecker : IChatHostHealthChecker
{
    private readonly IOptions<ChatClientSettings> _clientOptions;
    private readonly IHttpClientFactory _httpClientFactory;

    public OllamaChatHostHealthChecker(IOptions<ChatClientSettings> clientOptions, IHttpClientFactory httpClientFactory)
    {
        ArgumentNullException.ThrowIfNull(clientOptions);
        ArgumentNullException.ThrowIfNull(httpClientFactory);

        _clientOptions = clientOptions;
        _httpClientFactory = httpClientFactory;
    }

    public Task<OperationResult> CheckAsync(string? model, CancellationToken cancellationToken = default)
    {
        OperationResult configurationResult = this.ValidateConfiguration(model, out ChatModelSettings? modelOptions);
        if (configurationResult.IsFailed)
        {
            return Task.FromResult(configurationResult);
        }

        return this.CheckHostAsync(modelOptions!, cancellationToken);
    }

    private OperationResult ValidateConfiguration(string? model, out ChatModelSettings? modelOptions)
    {
        IList<ChatModelSettings> models = _clientOptions.Value?.Models ?? [];
        modelOptions = null;

        if (models.Count == 0)
        {
            return OperationResult.Failure("No chat model is configured.");
        }

        modelOptions = string.IsNullOrWhiteSpace(model)
            ? models.FirstOrDefault()
            : models.FirstOrDefault(x => string.Equals(x.Name, model, StringComparison.Ordinal));

        if (modelOptions == null)
        {
            return OperationResult.Failure(string.IsNullOrWhiteSpace(model)
                ? "No chat model is configured."
                : $"The model '{model}' is not configured.");
        }

        if (modelOptions.Url == null)
        {
            return OperationResult.Failure($"The URL of the model '{modelOptions.Name}' is not configured.");
        }

        return modelOptions.TimeoutSeconds <= 0
            ? OperationResult.Failure($"The timeout of the model '{modelOptions.Name}' must be greater than zero.")
            : OperationResult.Success();
    }

    private async Task<OperationResult> CheckHostAsync(ChatModelSettings modelOptions, CancellationToken cancellationToken)
    {
        HttpClient httpClient = _httpClientFactory.CreateClient(HttpClientConsts.CHAT_CLIENT_NAME);
        httpClient.Timeout = TimeSpan.FromSeconds(modelOptions.TimeoutSeconds);

        try
        {
            Uri tagsUri = new(modelOptions.Url!, "api/tags");
            using HttpResponseMessage response = await httpClient.GetAsync(tagsUri, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return OperationResult.Failure($"The Ollama host returned HTTP {(int)response.StatusCode}.");
            }

            return await this.ValidateModelAsync(response, modelOptions.Name, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (HttpRequestException exception)
        {
            return OperationResult.Failure($"Unable to reach the Ollama host: {exception.Message}");
        }
        catch (TaskCanceledException)
        {
            return OperationResult.Failure("The Ollama host health check timed out.");
        }
    }

    private async Task<OperationResult> ValidateModelAsync(HttpResponseMessage response, string modelName, CancellationToken cancellationToken)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));

            if (!document.RootElement.TryGetProperty("models", out JsonElement availableModels)
                || availableModels.ValueKind != JsonValueKind.Array)
            {
                return OperationResult.Failure("The Ollama host returned an invalid model list.");
            }

            foreach (JsonElement availableModel in availableModels.EnumerateArray())
            {
                if (availableModel.TryGetProperty("name", out JsonElement name)
                    && string.Equals(name.GetString(), modelName, StringComparison.Ordinal))
                {
                    return OperationResult.Success();
                }
            }

            return OperationResult.Failure($"The model '{modelName}' is not available on the Ollama host.");
        }
        catch (JsonException)
        {
            return OperationResult.Failure("The Ollama host returned an invalid response.");
        }
    }
}
