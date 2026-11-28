using OllamaSharp;

namespace redpen.core.Factories;

internal sealed class ChatClientFactory : IChatClientFactory
{
    private readonly IOptions<ChatClientSettings> _clientOptions;
    private readonly ILoggerFactory _loggerFactory;
    private readonly IHttpClientFactory _httpClientFactory;

    public ChatClientFactory(IOptions<ChatClientSettings> clientOptions, ILoggerFactory loggerFactory, IHttpClientFactory httpClientFactory)
    {
        _clientOptions = clientOptions ?? throw new ArgumentNullException(nameof(clientOptions));
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
    }

    public IChatClient CreateChatClient(string? model)
    {
        IList<ChatModelSettings> models = _clientOptions.Value?.Models ?? throw new InvalidOperationException("No model is configured.");
        ChatModelSettings modelOptions = (string.IsNullOrWhiteSpace(model)
            ? models.FirstOrDefault()
            : models.FirstOrDefault(x => string.Equals(x.Name, model, StringComparison.Ordinal)))
            ?? throw new InvalidOperationException($"The model '{model}' is not configured.");

        Uri clientUrl = modelOptions.Url ?? throw new InvalidOperationException($"The URL of the model '{modelOptions.Name}' is not configured.");
        string selectedModel = modelOptions.Name;
        int timeoutSeconds = modelOptions.TimeoutSeconds;

        HttpClient httpClient = _httpClientFactory.CreateClient(HttpClientConsts.CHAT_CLIENT_NAME);
        httpClient.BaseAddress = clientUrl;
        httpClient.Timeout = TimeSpan.FromSeconds(timeoutSeconds);

        IChatClient chatClient = selectedModel switch
        {
            ChatClientModelConsts.qwen3_4b_instruct_2507_q8_0 => new OllamaApiClient(httpClient, selectedModel),
            _ => throw new NotSupportedException($"The model '{selectedModel}' is not supported."),
        };

        return chatClient.AsBuilder()
            .UseLogging(_loggerFactory)
            .Build();
    }
}