using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application.Models;
using DavidKuehn.Portfolio.UI.Web.Shared.Results;

namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application;

/// <summary>
/// Reads work experience for the UI.
/// </summary>
public interface IWorkExperienceService
{
    /// <summary>
    /// Gets every job, most recent first.
    /// </summary>
    Task<ServiceResult<IReadOnlyList<JobSummary>>> GetJobsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets one job's details. Returns <see cref="ServiceResultStatus.NotFound"/> when no job has the ID.
    /// </summary>
    Task<ServiceResult<JobDetail>> GetJobAsync(Guid jobId, CancellationToken cancellationToken);
}