namespace redpen.abstractions.Options;

public class ChatModelSettings
{
    public string Name { get; set; } = string.Empty;
    public Uri? Url { get; set; }
    public int TimeoutSeconds { get; set; } = 100;
}
