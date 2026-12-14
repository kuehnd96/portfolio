namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application.Models;

/// <summary>
/// A job as shown in the work experience list.
/// </summary>
/// <param name="LatestTitle">The most recent title held at the company.</param>
public sealed record JobSummary(
    Guid Id,
    string Company,
    string CurrentCompanyName,
    string LatestTitle,
    int StartYear,
    int EndYear);