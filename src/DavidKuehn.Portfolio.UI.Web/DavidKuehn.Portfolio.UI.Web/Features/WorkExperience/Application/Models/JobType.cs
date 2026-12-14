namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application.Models;

/// <summary>
/// Work arrangement for a job. Values match the API's numeric JobType.
/// </summary>
public enum JobType
{
    /// <summary>
    /// The API sent a value this UI doesn't know about.
    /// </summary>
    Unknown = -1,
    Office = 0,
    Remote = 1,
    Hybrid = 2
}