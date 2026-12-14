using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application.Models;
using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure;
using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure.Contracts;

namespace DavidKuehn.Portfolio.UI.Web.UnitTests.Features.WorkExperience.Infrastructure;

public class WorkExperienceMapperTests
{
    private static readonly Guid JobId = Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff");

    [Fact]
    public void ToJobSummary_WhenCalled_MapsFieldsAndTitleToLatestTitle()
    {
        // Arrange
        JobListItemResponse response = new(JobId, 2021, 2024, "Contoso", "Contoso Ltd", "Senior Engineer");

        // Act
        JobSummary result = WorkExperienceMapper.ToJobSummary(response);

        // Assert
        Assert.Equal(new JobSummary(JobId, "Contoso", "Contoso Ltd", "Senior Engineer", 2021, 2024), result);
    }

    [Fact]
    public void ToJobSummaries_WhenCalled_PreservesApiOrder()
    {
        // Arrange
        JobListItemResponse newer = new(Guid.NewGuid(), 2021, 2024, "New Co", "New Co", "Engineer");
        JobListItemResponse older = new(Guid.NewGuid(), 2018, 2020, "Old Co", "Old Co", "Developer");

        // Act
        IReadOnlyList<JobSummary> result = WorkExperienceMapper.ToJobSummaries([newer, older]);

        // Assert
        Assert.Equal([newer.Id, older.Id], result.Select(job => job.Id));
    }

    [Fact]
    public void ToJobDetail_WhenCalled_MapsJobFields()
    {
        // Arrange
        JobResponse response = CreateJobResponse(type: 1);

        // Act
        JobDetail result = WorkExperienceMapper.ToJobDetail(response);

        // Assert
        Assert.Equal(
            (JobId, "Contoso", "Contoso Ltd", 2018, 2024),
            (result.Id, result.Company, result.CurrentCompanyName, result.StartYear, result.EndYear));
    }

    [Theory]
    [InlineData(0, JobType.Office)]
    [InlineData(1, JobType.Remote)]
    [InlineData(2, JobType.Hybrid)]
    public void ToJobDetail_WhenTypeIsKnown_MapsJobType(int apiType, JobType expected)
    {
        // Arrange
        JobResponse response = CreateJobResponse(type: apiType);

        // Act
        JobDetail result = WorkExperienceMapper.ToJobDetail(response);

        // Assert
        Assert.Equal(expected, result.Type);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(99)]
    public void ToJobDetail_WhenTypeIsUndefined_MapsToUnknown(int apiType)
    {
        // Arrange
        JobResponse response = CreateJobResponse(type: apiType);

        // Act
        JobDetail result = WorkExperienceMapper.ToJobDetail(response);

        // Assert
        Assert.Equal(JobType.Unknown, result.Type);
    }

    [Fact]
    public void ToJobDetail_WhenTitlesAreUnordered_OrdersTitlesMostRecentFirst()
    {
        // Arrange
        JobResponse response = CreateJobResponse(titles:
        [
            CreateTitleResponse("Engineer", 2018, 2020),
            CreateTitleResponse("Principal Engineer", 2022, 2024),
            CreateTitleResponse("Senior Engineer", 2020, 2022)
        ]);

        // Act
        JobDetail result = WorkExperienceMapper.ToJobDetail(response);

        // Assert
        Assert.Equal(["Principal Engineer", "Senior Engineer", "Engineer"], result.Titles.Select(title => title.Name));
    }

    [Fact]
    public void ToJobDetail_WhenTitlesAndSkillsAreMissing_ReturnsEmptyCollections()
    {
        // Arrange
        JobResponse response = CreateJobResponse() with { Titles = null, Skills = null };

        // Act
        JobDetail result = WorkExperienceMapper.ToJobDetail(response);

        // Assert
        Assert.True(result.Titles.Count == 0 && result.Skills.Count == 0);
    }

    [Fact]
    public void ToJobTitle_WhenCalled_MapsTitleNameToName()
    {
        // Arrange
        TitleResponse response = CreateTitleResponse("Senior Engineer", 2020, 2022);

        // Act
        JobTitle result = WorkExperienceMapper.ToJobTitle(response);

        // Assert
        Assert.Equal(
            (response.Id, "Senior Engineer", 2020, 2022, "Built things"),
            (result.Id, result.Name, result.StartYear, result.EndYear, result.Details));
    }

    [Fact]
    public void ToJobTitle_WhenDetailsAreNull_MapsToEmptyString()
    {
        // Arrange
        TitleResponse response = CreateTitleResponse("Engineer", 2018, 2020) with { Details = null };

        // Act
        JobTitle result = WorkExperienceMapper.ToJobTitle(response);

        // Assert
        Assert.Equal(string.Empty, result.Details);
    }

    [Fact]
    public void ToJobSkill_WhenTypeIsKnown_MapsAllFields()
    {
        // Arrange
        SkillResponse response = new(Guid.NewGuid(), "C#", 1);

        // Act
        JobSkill result = WorkExperienceMapper.ToJobSkill(response);

        // Assert
        Assert.Equal(new JobSkill(response.Id, "C#", SkillType.Technical), result);
    }

    [Fact]
    public void ToJobSkill_WhenTypeIsUndefined_MapsToNone()
    {
        // Arrange
        SkillResponse response = new(Guid.NewGuid(), "Mystery", 42);

        // Act
        JobSkill result = WorkExperienceMapper.ToJobSkill(response);

        // Assert
        Assert.Equal(SkillType.None, result.Type);
    }

    [Fact]
    public void ToBulletPoints_WhenTextHasMultipleLines_ReturnsTrimmedNonEmptyLines()
    {
        // Arrange
        const string bulletPoints = "Led the team\r\n\r\n  Shipped the API  \nCut costs";

        // Act
        IReadOnlyList<string> result = WorkExperienceMapper.ToBulletPoints(bulletPoints);

        // Assert
        Assert.Equal(["Led the team", "Shipped the API", "Cut costs"], result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ToBulletPoints_WhenTextIsBlank_ReturnsEmptyList(string? bulletPoints)
    {
        // Act
        IReadOnlyList<string> result = WorkExperienceMapper.ToBulletPoints(bulletPoints);

        // Assert
        Assert.Empty(result);
    }

    private static JobResponse CreateJobResponse(int type = 0, IReadOnlyList<TitleResponse>? titles = null) => new(
        JobId,
        2018,
        2024,
        "Contoso",
        "Contoso Ltd",
        type,
        titles ?? [CreateTitleResponse("Engineer", 2018, 2024)],
        [new SkillResponse(Guid.NewGuid(), "C#", 1)]);

    private static TitleResponse CreateTitleResponse(string name, int startYear, int endYear) =>
        new(Guid.NewGuid(), name, startYear, endYear, "Built things", "Shipped features");
}