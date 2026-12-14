namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure;

/// <summary>
/// Relative routes of the work experience endpoints on the Portfolio Web API.
/// </summary>
internal static class WorkExperienceApiRoutes
{
    public const string GetJobs = "workexperience/GetJobs";

    public static string GetJob(Guid jobId) => $"workexperience/GetJob/{jobId}";
}