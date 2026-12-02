namespace redpen.abstractions.Services;

public interface IChatHostHealthService
{
    Task<OperationResult> CheckAsync(string? model, CancellationToken cancellationToken = default);
}
