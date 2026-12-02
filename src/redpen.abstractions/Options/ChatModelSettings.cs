namespace redpen.abstractions.Options;

public class ChatModelSettings
{
    public string Name { get; set; } = string.Empty;
    public EChatProvider Provider { get; set; } = EChatProvider.Ollama;
    public Uri? Url { get; set; }
    public int TimeoutSeconds { get; set; } = 100;
}
