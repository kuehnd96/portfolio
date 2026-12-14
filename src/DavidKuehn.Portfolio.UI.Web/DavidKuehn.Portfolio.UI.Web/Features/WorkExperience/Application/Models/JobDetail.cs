namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application.Models;

/// <summary>
/// Full, read-only details of a job.
/// </summary>
/// <param name="Titles">Titles held at the company, most recent first.</param>
public sealed record JobDetail(
    Guid Id,
    string Company,
    string CurrentCompanyName,
    JobType Type,
    int StartYear,
    int EndYear,
    IReadOnlyList<JobTitle> Titles,
    IReadOnlyList<JobSkill> Skills);