namespace DavidKuehn.Portfolio.UI.Web.Shared.PortfolioApi;

public static class PortfolioApiConstants
{
    /// <summary>
    /// Configuration section that binds to <see cref="PortfolioApiOptions"/>.
    /// </summary>
    public const string SectionName = "PortfolioApi";

    /// <summary>
    /// Header the Portfolio Web API reads the API key from.
    /// </summary>
    public const string ApiKeyHeaderName = "X-API-KEY";

    /// <summary>
    /// Environment variable holding the API key. The AppHost passes the same variable to the Web API and the UI.
    /// </summary>
    public const string ApiKeyEnvironmentName = "PORTFOLIO_API_KEY";
}