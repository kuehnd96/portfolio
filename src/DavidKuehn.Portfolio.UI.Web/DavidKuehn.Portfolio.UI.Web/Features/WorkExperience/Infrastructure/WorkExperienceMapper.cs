using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application.Models;
using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure.Contracts;

namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure;

/// <summary>
/// Maps API responses to the UI's work experience models.
/// </summary>
internal static class WorkExperienceMapper
{
    private static readonly char[] LineSeparators = ['\r', '\n'];

    public static IReadOnlyList<JobSummary> ToJobSummaries(IEnumerable<JobListItemResponse> jobs) =>
        [.. jobs.Select(ToJobSummary)];

    public static JobSummary ToJobSummary(JobListItemResponse job) => new(
        job.Id,
        job.Company,
        job.CurrentCompanyName,
        LatestTitle: job.Title,
        job.StartYear,
        job.EndYear);

    public static JobDetail ToJobDetail(JobResponse job) => new(
        job.Id,
        job.Company,
        job.CurrentCompanyName,
        ToJobType(job.Type),
        job.StartYear,
        job.EndYear,
        [.. (job.Titles ?? [])
            .OrderByDescending(title => title.StartYear)
            .ThenByDescending(title => title.EndYear)
            .Select(ToJobTitle)],
        [.. (job.Skills ?? []).Select(ToJobSkill)]);

    public static JobTitle ToJobTitle(TitleResponse title) => new(
        title.Id,
        title.TitleName,
        title.StartYear,
        title.EndYear,
        title.Details ?? string.Empty,
        ToBulletPoints(title.BulletPoints));

    public static JobSkill ToJobSkill(SkillResponse skill) => new(
        skill.Id,
        skill.Name,
        Enum.IsDefined((SkillType)skill.Type) ? (SkillType)skill.Type : SkillType.None);

    /// <summary>
    /// Splits the API's single bullet point string into one entry per non-empty line.
    /// </summary>
    public static IReadOnlyList<string> ToBulletPoints(string? bulletPoints) =>
        string.IsNullOrWhiteSpace(bulletPoints)
            ? []
            : bulletPoints.Split(LineSeparators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static JobType ToJobType(int type) =>
        Enum.IsDefined((JobType)type) && type != (int)JobType.Unknown ? (JobType)type : JobType.Unknown;
}