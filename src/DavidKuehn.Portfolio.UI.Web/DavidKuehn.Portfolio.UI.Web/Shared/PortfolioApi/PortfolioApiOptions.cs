using System.ComponentModel.DataAnnotations;

namespace DavidKuehn.Portfolio.UI.Web.Shared.PortfolioApi;

/// <summary>
/// Settings for calling the Portfolio Web API. Bound from the "PortfolioApi" section.
/// </summary>
public sealed class PortfolioApiOptions
{
    /// <summary>
    /// Base address of the API, e.g. "https+http://portfolio-webapi" for Aspire service discovery.
    /// </summary>
    [Required]
    public Uri? BaseAddress { get; set; }

    /// <summary>
    /// API key sent in the X-API-KEY header. Read from the PORTFOLIO_API_KEY environment variable, never appsettings.
    /// </summary>
    [Required]
    public string ApiKey { get; set; } = string.Empty;
}