namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application.Models;

/// <summary>
/// A title held at a job.
/// </summary>
public sealed record JobTitle(
    Guid Id,
    string Name,
    int StartYear,
    int EndYear,
    string Details,
    IReadOnlyList<string> BulletPoints);