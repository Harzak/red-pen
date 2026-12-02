namespace redpen.core.tests.Services;

[TestClass]
public sealed class OllamaChatHostHealthCheckerTests
{
    [TestMethod]
    public async Task CheckAsync_ModelNotConfigured_ReturnsFailure()
    {
        // Arrange
        ChatClientSettings settings = new();
        settings.Models.Add(new ChatModelSettings
        {
            Name = "qwen:4b",
            Url = new Uri("http://localhost:11434"),
        });

        IOptions<ChatClientSettings> options = Options.Create(settings);
        IHttpClientFactory httpClientFactory = A.Fake<IHttpClientFactory>();

        OllamaChatHostHealthChecker service = new(options, httpClientFactory);

        // Act
        OperationResult result = await service.CheckAsync("missing:4b").ConfigureAwait(false);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("missing:4b");
    }

    [TestMethod]
    public void Create_OllamaModel_ReturnsOllamaHealthService()
    {
        // Arrange
        ChatClientSettings settings = new();
        settings.Models.Add(new ChatModelSettings
        {
            Name = "qwen:4b",
            Provider = EChatProvider.Ollama,
            Url = new Uri("http://localhost:11434"),
        });

        IOptions<ChatClientSettings> options = Options.Create(settings);
        IHttpClientFactory httpClientFactory = A.Fake<IHttpClientFactory>();
        ChatHostHealthCheckerFactory factory = new(options, httpClientFactory);

        // Act
        IChatHostHealthChecker result = factory.Create("qwen:4b");

        // Assert
        result.Should().BeOfType<OllamaChatHostHealthChecker>();
    }

    [TestMethod]
    public async Task CheckAsync_NoModelsConfigured_ReturnsFailure()
    {
        // Arrange
        IOptions<ChatClientSettings> options = Options.Create(new ChatClientSettings());
        IHttpClientFactory httpClientFactory = A.Fake<IHttpClientFactory>();

        OllamaChatHostHealthChecker service = new(options, httpClientFactory);

        // Act
        OperationResult result = await service.CheckAsync(null).ConfigureAwait(false);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("No chat model");
    }
}
