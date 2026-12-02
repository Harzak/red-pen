namespace redpen.core.Configurations;

/// <summary>
/// Provides extension methods for registering core-layer service dependencies with the dependency injection container.
/// </summary>
public static class ServiceCollectionExtension
{
    /// <summary>
    /// Adds core-layer service dependencies to the dependency injection container.
    /// </summary>
    public static IServiceCollection AddCoreDependencies(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<ITextCorrectionService, TextCorrectionService>();
        services.AddSingleton<IChatClientFactory, ChatClientFactory>();
        services.AddSingleton<IChatHostHealthService, ChatHostHealthService>();
        services.AddSingleton<IChatHostHealthCheckerFactory, ChatHostHealthCheckerFactory>();
        services.AddSingleton<IPromptFactory, PromptFactory>();


        services.AddTransient<LoggingHttpMessageHandler>();
        services.AddHttpClient(HttpClientConsts.CHAT_CLIENT_NAME)
            .AddHttpMessageHandler<LoggingHttpMessageHandler>();

        return services;
    }

    public static IServiceCollection ConfigureCoreDependencies(this IServiceCollection services, IConfiguration configureOptions)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configureOptions);

        services.Configure<ChatClientSettings>(configureOptions.GetSection("ChatClient").Bind);

        return services;
    }
}
