using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application;
using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application.Models;
using DavidKuehn.Portfolio.UI.Web.Shared.Results;
using Polly;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure;

/// <summary>
/// Reads work experience from the Portfolio Web API.
/// </summary>
public sealed partial class WorkExperienceApiClient(HttpClient httpClient, ILogger<WorkExperienceApiClient> logger)
    : IWorkExperienceService
{
    internal const string JobsUnavailableMessage = "Work experience is unavailable right now. Please try again later.";
    internal const string JobUnavailableMessage = "This job is unavailable right now. Please try again later.";
    internal const string JobNotFoundMessage = "The requested job could not be found.";

    public Task<ServiceResult<IReadOnlyList<JobSummary>>> GetJobsAsync(CancellationToken cancellationToken) =>
        GetAsync(
            WorkExperienceApiRoutes.GetJobs,
            WorkExperienceJsonContext.Default.IReadOnlyListJobListItemResponse,
            WorkExperienceMapper.ToJobSummaries,
            JobsUnavailableMessage,
            notFoundMessage: null,
            cancellationToken);

    public Task<ServiceResult<JobDetail>> GetJobAsync(Guid jobId, CancellationToken cancellationToken)
    {
        // The API throws (500) for an empty ID, so treat it as "no such job" without calling it.
        if (jobId == Guid.Empty)
        {
            return Task.FromResult(ServiceResult<JobDetail>.NotFound(JobNotFoundMessage));
        }

        return GetAsync(
            WorkExperienceApiRoutes.GetJob(jobId),
            WorkExperienceJsonContext.Default.JobResponse,
            WorkExperienceMapper.ToJobDetail,
            JobUnavailableMessage,
            JobNotFoundMessage,
            cancellationToken);
    }

    /// <summary>
    /// Sends a GET and maps the body. 404 becomes NotFound when <paramref name="notFoundMessage"/> is given;
    /// any other failure (bad status, network, resilience rejection, unreadable body) becomes Error.
    /// Cancellation is not caught.
    /// </summary>
    private async Task<ServiceResult<TModel>> GetAsync<TResponse, TModel>(
        string route,
        JsonTypeInfo<TResponse> responseTypeInfo,
        Func<TResponse, TModel> map,
        string errorMessage,
        string? notFoundMessage,
        CancellationToken cancellationToken)
    {
        try
        {
            using HttpResponseMessage response = await httpClient.GetAsync(route, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound && notFoundMessage is not null)
            {
                return ServiceResult<TModel>.NotFound(notFoundMessage);
            }

            if (!response.IsSuccessStatusCode)
            {
                LogUnsuccessfulStatus(logger, route, (int)response.StatusCode);
                return ServiceResult<TModel>.Error(errorMessage);
            }

            TResponse? body = await response.Content.ReadFromJsonAsync(responseTypeInfo, cancellationToken);

            if (body is null)
            {
                LogEmptyBody(logger, route);
                return ServiceResult<TModel>.Error(errorMessage);
            }

            return ServiceResult<TModel>.Success(map(body));
        }
        catch (Exception exception) when (exception is HttpRequestException or ExecutionRejectedException or JsonException)
        {
            LogRequestFailed(logger, exception, route);
            return ServiceResult<TModel>.Error(errorMessage);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Portfolio API request to {Route} returned status {StatusCode}.")]
    private static partial void LogUnsuccessfulStatus(ILogger logger, string route, int statusCode);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Portfolio API request to {Route} returned an empty body.")]
    private static partial void LogEmptyBody(ILogger logger, string route);

    [LoggerMessage(Level = LogLevel.Error, Message = "Portfolio API request to {Route} failed.")]
    private static partial void LogRequestFailed(ILogger logger, Exception exception, string route);
}