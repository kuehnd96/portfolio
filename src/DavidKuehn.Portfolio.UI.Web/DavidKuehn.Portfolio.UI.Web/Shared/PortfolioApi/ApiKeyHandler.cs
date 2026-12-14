using Microsoft.Extensions.Options;

namespace DavidKuehn.Portfolio.UI.Web.Shared.PortfolioApi;

/// <summary>
/// Adds the Portfolio Web API key to every outgoing request.
/// </summary>
public sealed class ApiKeyHandler(IOptions<PortfolioApiOptions> options) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Remove(PortfolioApiConstants.ApiKeyHeaderName);
        request.Headers.Add(PortfolioApiConstants.ApiKeyHeaderName, options.Value.ApiKey);

        return base.SendAsync(request, cancellationToken);
    }
}