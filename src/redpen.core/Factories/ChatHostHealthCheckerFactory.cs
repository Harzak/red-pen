namespace redpen.core.Factories;

internal sealed class ChatHostHealthCheckerFactory : IChatHostHealthCheckerFactory
{
    private readonly IOptions<ChatClientSettings> _clientOptions;
    private readonly IHttpClientFactory _httpClientFactory;

    public ChatHostHealthCheckerFactory(IOptions<ChatClientSettings> clientOptions, IHttpClientFactory httpClientFactory)
    {
        ArgumentNullException.ThrowIfNull(clientOptions);
        ArgumentNullException.ThrowIfNull(httpClientFactory);

        _clientOptions = clientOptions;
        _httpClientFactory = httpClientFactory;
    }

    public IChatHostHealthChecker Create(string? model)
    {
        IList<ChatModelSettings> models = _clientOptions.Value?.Models ?? [];
        ChatModelSettings? modelOptions = string.IsNullOrWhiteSpace(model)
            ? models.FirstOrDefault()
            : models.FirstOrDefault(x => string.Equals(x.Name, model, StringComparison.Ordinal));

        if (modelOptions == null)
        {
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(model)
                ? "No chat model is configured."
                : $"The model '{model}' is not configured.");
        }

        return modelOptions.Provider switch
        {
            EChatProvider.Ollama => new OllamaChatHostHealthChecker(_clientOptions, _httpClientFactory),
            _ => throw new NotSupportedException($"The provider '{modelOptions.Provider}' is not supported."),
        };
    }
}
