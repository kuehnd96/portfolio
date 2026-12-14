using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application.Models;
using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure;
using DavidKuehn.Portfolio.UI.Web.Shared.Results;
using DavidKuehn.Portfolio.UI.Web.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;
using Polly.Timeout;
using System.Net;

namespace DavidKuehn.Portfolio.UI.Web.UnitTests.Features.WorkExperience.Infrastructure;

public class WorkExperienceApiClientTests
{
    private static readonly Uri BaseAddress = new("https://api.test/");
    private static readonly Guid JobId = Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff");

    private const string JobsJson = """
        [
          {
            "id": "6f9619ff-8b86-d011-b42d-00c04fc964ff",
            "startYear": 2021,
            "endYear": 2024,
            "company": "Contoso",
            "currentCompanyName": "Contoso Ltd",
            "title": "Senior Engineer"
          }
        ]
        """;

    private const string JobJson = """
        {
          "id": "6f9619ff-8b86-d011-b42d-00c04fc964ff",
          "startYear": 2018,
          "endYear": 2024,
          "company": "Contoso",
          "currentCompanyName": "Contoso Ltd",
          "type": 2,
          "titles": [
            {
              "id": "11111111-1111-1111-1111-111111111111",
              "titleName": "Senior Engineer",
              "startYear": 2021,
              "endYear": 2024,
              "details": "Led delivery",
              "bulletPoints": "Led the team\nShipped the API"
            }
          ],
          "skills": [
            { "id": "22222222-2222-2222-2222-222222222222", "name": "C#", "type": 1 }
          ]
        }
        """;

    [Fact]
    public async Task GetJobsAsync_WhenApiReturnsJobs_ReturnsMappedSummaries()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { ResponseContent = JobsJson };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        ServiceResult<IReadOnlyList<JobSummary>> result = await sut.GetJobsAsync(CancellationToken.None);

        // Assert
        Assert.Equal([new JobSummary(JobId, "Contoso", "Contoso Ltd", "Senior Engineer", 2021, 2024)], result.Value);
    }

    [Fact]
    public async Task GetJobsAsync_WhenCalled_RequestsJobsRoute()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { ResponseContent = JobsJson };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        await sut.GetJobsAsync(CancellationToken.None);

        // Assert
        Assert.Equal(new Uri(BaseAddress, "workexperience/GetJobs"), handler.Requests.Single().RequestUri);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task GetJobsAsync_WhenApiReturnsFailureStatus_ReturnsErrorResult(HttpStatusCode statusCode)
    {
        // Arrange
        StubHttpMessageHandler handler = new() { StatusCode = statusCode, ResponseContent = "\"failure\"" };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        ServiceResult<IReadOnlyList<JobSummary>> result = await sut.GetJobsAsync(CancellationToken.None);

        // Assert
        Assert.Equal(ServiceResultStatus.Error, result.Status);
    }

    [Fact]
    public async Task GetJobsAsync_WhenRequestFails_ReturnsErrorResult()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { ExceptionToThrow = new HttpRequestException("Connection refused") };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        ServiceResult<IReadOnlyList<JobSummary>> result = await sut.GetJobsAsync(CancellationToken.None);

        // Assert
        Assert.Equal(ServiceResultStatus.Error, result.Status);
    }

    [Fact]
    public async Task GetJobsAsync_WhenResiliencePipelineTimesOut_ReturnsErrorResult()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { ExceptionToThrow = new TimeoutRejectedException() };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        ServiceResult<IReadOnlyList<JobSummary>> result = await sut.GetJobsAsync(CancellationToken.None);

        // Assert
        Assert.Equal(ServiceResultStatus.Error, result.Status);
    }

    [Fact]
    public async Task GetJobsAsync_WhenResponseIsMalformed_ReturnsErrorResult()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { ResponseContent = "{ not json" };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        ServiceResult<IReadOnlyList<JobSummary>> result = await sut.GetJobsAsync(CancellationToken.None);

        // Assert
        Assert.Equal(ServiceResultStatus.Error, result.Status);
    }

    [Fact]
    public async Task GetJobAsync_WhenApiReturnsJob_ReturnsMappedDetail()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { ResponseContent = JobJson };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        ServiceResult<JobDetail> result = await sut.GetJobAsync(JobId, CancellationToken.None);

        // Assert
        Assert.Equal(
            (JobId, "Contoso", JobType.Hybrid, "Senior Engineer", 2, "C#"),
            (result.Value?.Id, result.Value?.Company, result.Value?.Type,
                result.Value?.Titles.Single().Name, result.Value?.Titles.Single().BulletPoints.Count,
                result.Value?.Skills.Single().Name));
    }

    [Fact]
    public async Task GetJobAsync_WhenCalled_RequestsJobRoute()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { ResponseContent = JobJson };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        await sut.GetJobAsync(JobId, CancellationToken.None);

        // Assert
        Assert.Equal(new Uri(BaseAddress, $"workexperience/GetJob/{JobId}"), handler.Requests.Single().RequestUri);
    }

    [Fact]
    public async Task GetJobAsync_WhenApiReturnsNotFound_ReturnsNotFoundResult()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { StatusCode = HttpStatusCode.NotFound, ResponseContent = "\"Job not found.\"" };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        ServiceResult<JobDetail> result = await sut.GetJobAsync(JobId, CancellationToken.None);

        // Assert
        Assert.Equal(ServiceResultStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task GetJobAsync_WhenApiReturnsServerError_ReturnsErrorResult()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { StatusCode = HttpStatusCode.InternalServerError };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        ServiceResult<JobDetail> result = await sut.GetJobAsync(JobId, CancellationToken.None);

        // Assert
        Assert.Equal(ServiceResultStatus.Error, result.Status);
    }

    [Fact]
    public async Task GetJobAsync_WhenJobIdIsEmpty_ReturnsNotFoundResult()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { ResponseContent = JobJson };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        ServiceResult<JobDetail> result = await sut.GetJobAsync(Guid.Empty, CancellationToken.None);

        // Assert
        Assert.Equal(ServiceResultStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task GetJobAsync_WhenJobIdIsEmpty_DoesNotCallApi()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { ResponseContent = JobJson };
        WorkExperienceApiClient sut = CreateSut(handler);

        // Act
        await sut.GetJobAsync(Guid.Empty, CancellationToken.None);

        // Assert
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task GetJobAsync_WhenCancelled_ThrowsOperationCanceledException()
    {
        // Arrange
        StubHttpMessageHandler handler = new() { ResponseContent = JobJson };
        WorkExperienceApiClient sut = CreateSut(handler);
        using CancellationTokenSource cancellationTokenSource = new();
        await cancellationTokenSource.CancelAsync();

        // Act / Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => sut.GetJobAsync(JobId, cancellationTokenSource.Token));
    }

    private static WorkExperienceApiClient CreateSut(StubHttpMessageHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = BaseAddress }, NullLogger<WorkExperienceApiClient>.Instance);
}