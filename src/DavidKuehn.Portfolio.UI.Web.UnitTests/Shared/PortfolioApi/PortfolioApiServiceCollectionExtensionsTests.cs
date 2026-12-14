using DavidKuehn.Portfolio.UI.Web.Shared.PortfolioApi;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DavidKuehn.Portfolio.UI.Web.UnitTests.Shared.PortfolioApi;

public class PortfolioApiServiceCollectionExtensionsTests
{
    private const string ApiKeyConfigurationKey = PortfolioApiConstants.ApiKeyEnvironmentName;
    private const string SectionApiKeyConfigurationKey = "PortfolioApi:ApiKey";
    private const string BaseAddressConfigurationKey = "PortfolioApi:BaseAddress";
    private const string BaseAddress = "https://api.test/";

    [Fact]
    public void AddPortfolioApi_WhenApiKeyEnvironmentVariableSet_UsesItAsApiKey()
    {
        // Arrange
        IOptions<PortfolioApiOptions> options = BuildOptions(new()
        {
            [BaseAddressConfigurationKey] = BaseAddress,
            [ApiKeyConfigurationKey] = "environment-key"
        });

        // Act
        string apiKey = options.Value.ApiKey;

        // Assert
        Assert.Equal("environment-key", apiKey);
    }

    [Fact]
    public void AddPortfolioApi_WhenOnlySectionApiKeySet_UsesSectionValue()
    {
        // Arrange
        IOptions<PortfolioApiOptions> options = BuildOptions(new()
        {
            [BaseAddressConfigurationKey] = BaseAddress,
            [SectionApiKeyConfigurationKey] = "section-key"
        });

        // Act
        string apiKey = options.Value.ApiKey;

        // Assert
        Assert.Equal("section-key", apiKey);
    }

    [Fact]
    public void AddPortfolioApi_WhenNoApiKeySet_FailsValidation()
    {
        // Arrange
        IOptions<PortfolioApiOptions> options = BuildOptions(new()
        {
            [BaseAddressConfigurationKey] = BaseAddress
        });

        // Act and assert
        Assert.Throws<OptionsValidationException>(() => options.Value);
    }

    private static IOptions<PortfolioApiOptions> BuildOptions(Dictionary<string, string?> settings)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        ServiceCollection services = new();
        services.AddPortfolioApi(configuration);

        return services.BuildServiceProvider().GetRequiredService<IOptions<PortfolioApiOptions>>();
    }
}