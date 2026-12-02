namespace redpen.core.Interfaces;

internal interface IChatHostHealthCheckerFactory
{
    IChatHostHealthChecker Create(string? model);
}
