using DavidKuehn.Portfolio.UI.Web.Shared.PortfolioApi;
using DavidKuehn.Portfolio.UI.Web.UnitTests.TestDoubles;
using Microsoft.Extensions.Options;

namespace DavidKuehn.Portfolio.UI.Web.UnitTests.Shared.PortfolioApi;

public class ApiKeyHandlerTests
{
    private const string ApiKey = "test-api-key";
    private const string RequestUri = "https://api.test/workexperience/GetJobs";

    [Fact]
    public async Task SendAsync_WhenCalled_AddsApiKeyHeader()
    {
        // Arrange
        StubHttpMessageHandler innerHandler = new();
        using HttpMessageInvoker invoker = CreateInvoker(innerHandler);

        // Act
        await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, RequestUri), CancellationToken.None);

        // Assert
        Assert.Equal([ApiKey], innerHandler.Requests.Single().Headers.GetValues(PortfolioApiConstants.ApiKeyHeaderName));
    }

    [Fact]
    public async Task SendAsync_WhenHeaderAlreadyPresent_ReplacesValue()
    {
        // Arrange
        StubHttpMessageHandler innerHandler = new();
        using HttpMessageInvoker invoker = CreateInvoker(innerHandler);
        HttpRequestMessage request = new(HttpMethod.Get, RequestUri);
        request.Headers.Add(PortfolioApiConstants.ApiKeyHeaderName, "stale-key");

        // Act
        await invoker.SendAsync(request, CancellationToken.None);

        // Assert
        Assert.Equal([ApiKey], innerHandler.Requests.Single().Headers.GetValues(PortfolioApiConstants.ApiKeyHeaderName));
    }

    private static HttpMessageInvoker CreateInvoker(StubHttpMessageHandler innerHandler)
    {
        ApiKeyHandler handler = new(Options.Create(new PortfolioApiOptions { ApiKey = ApiKey }))
        {
            InnerHandler = innerHandler
        };

        return new HttpMessageInvoker(handler);
    }
}