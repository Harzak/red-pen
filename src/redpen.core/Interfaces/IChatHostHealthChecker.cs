namespace redpen.core.Interfaces;

internal interface IChatHostHealthChecker
{
    Task<OperationResult> CheckAsync(string? model, CancellationToken cancellationToken = default);
}
