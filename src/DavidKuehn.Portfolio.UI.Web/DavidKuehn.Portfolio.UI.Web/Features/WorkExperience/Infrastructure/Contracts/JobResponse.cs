namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure.Contracts;

/// <summary>
/// JSON shape returned by GET workexperience/GetJob/{jobId}.
/// </summary>
/// <param name="Type">The API's JobType enum, serialized as a number.</param>
internal sealed record JobResponse(
    Guid Id,
    int StartYear,
    int EndYear,
    string Company,
    string CurrentCompanyName,
    int Type,
    IReadOnlyList<TitleResponse>? Titles,
    IReadOnlyList<SkillResponse>? Skills);