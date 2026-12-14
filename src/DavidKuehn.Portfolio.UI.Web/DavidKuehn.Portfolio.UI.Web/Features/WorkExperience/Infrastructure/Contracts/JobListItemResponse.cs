namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure.Contracts;

/// <summary>
/// JSON shape of one item from GET workexperience/GetJobs.
/// </summary>
/// <param name="Title">The latest title held at the company.</param>
internal sealed record JobListItemResponse(
    Guid Id,
    int StartYear,
    int EndYear,
    string Company,
    string CurrentCompanyName,
    string Title);