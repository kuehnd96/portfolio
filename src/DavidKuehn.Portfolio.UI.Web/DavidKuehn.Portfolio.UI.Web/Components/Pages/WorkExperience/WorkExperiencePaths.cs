namespace DavidKuehn.Portfolio.UI.Web.Components.Pages.WorkExperience;

/// <summary>
/// Links to the work experience pages. Keep in step with the @page directives.
/// </summary>
public static class WorkExperiencePaths
{
    public const string List = "work-experience";

    public static string Details(Guid jobId) => $"{List}/{jobId}";
}