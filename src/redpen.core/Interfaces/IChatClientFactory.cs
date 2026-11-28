namespace redpen.core.Interfaces;

internal interface IChatClientFactory
{
    IChatClient CreateChatClient(string? model);
}