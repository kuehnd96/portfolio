using Microsoft.Extensions.Options;

namespace DavidKuehn.Portfolio.UI.Web.Shared.PortfolioApi;

public static class PortfolioApiServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Portfolio Web API options and the API key handler. Call once at startup.
    /// </summary>
    public static IServiceCollection AddPortfolioApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<PortfolioApiOptions>()
            .Bind(configuration.GetSection(PortfolioApiConstants.SectionName))
            .PostConfigure(options =>
                options.ApiKey = configuration[PortfolioApiConstants.ApiKeyEnvironmentName] ?? options.ApiKey)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddTransient<ApiKeyHandler>();

        return services;
    }

    /// <summary>
    /// Registers a typed HttpClient for a feature service that calls the Portfolio Web API.
    /// The client gets the configured base address and the API key header.
    /// </summary>
    public static IHttpClientBuilder AddPortfolioApiClient<TClient, TImplementation>(this IServiceCollection services)
        where TClient : class
        where TImplementation : class, TClient
    {
        return services
            .AddHttpClient<TClient, TImplementation>((serviceProvider, client) =>
                client.BaseAddress = serviceProvider.GetRequiredService<IOptions<PortfolioApiOptions>>().Value.BaseAddress)
            .AddHttpMessageHandler<ApiKeyHandler>();
    }
}