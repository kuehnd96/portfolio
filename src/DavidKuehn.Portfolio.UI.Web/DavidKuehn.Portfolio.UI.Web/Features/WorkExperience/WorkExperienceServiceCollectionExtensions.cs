using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application;
using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure;
using DavidKuehn.Portfolio.UI.Web.Shared.PortfolioApi;

namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience;

public static class WorkExperienceServiceCollectionExtensions
{
    /// <summary>
    /// Registers the work experience feature. Requires <see cref="PortfolioApiServiceCollectionExtensions.AddPortfolioApi"/>.
    /// </summary>
    public static IServiceCollection AddWorkExperience(this IServiceCollection services)
    {
        services.AddPortfolioApiClient<IWorkExperienceService, WorkExperienceApiClient>();

        return services;
    }
}