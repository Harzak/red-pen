namespace redpen.core.Services;

internal sealed class ChatHostHealthService : IChatHostHealthService
{
    private readonly IChatHostHealthCheckerFactory _healthCheckerFactory;

    public ChatHostHealthService(IChatHostHealthCheckerFactory healthCheckerFactory)
    {
        ArgumentNullException.ThrowIfNull(healthCheckerFactory);

        _healthCheckerFactory = healthCheckerFactory;
    }

    public Task<OperationResult> CheckAsync(string? model, CancellationToken cancellationToken = default)
    {
        IChatHostHealthChecker healthChecker = _healthCheckerFactory.Create(model);
        return healthChecker.CheckAsync(model, cancellationToken);
    }
}
