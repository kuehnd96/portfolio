using Dapper;
using DavidKuehn.Portfolio.Core.WorkExperience.Enums;
using DavidKuehn.Portfolio.Core.WorkExperience.Interfaces;
using DavidKuehn.Portfolio.Infrastructure.WorkExperience.Adapters;
using Microsoft.Data.SqlClient;
using System.Data;
using CoreModels = DavidKuehn.Portfolio.Core.WorkExperience.Models;
using DataModels = DavidKuehn.Portfolio.Infrastructure.WorkExperience.Data.Models;

namespace DavidKuehn.Portfolio.Infrastructure.WorkExperience.Data;

public class WorkExperienceData(string connectionString) : IWorkExperienceData
{
    private const string GetJobProcedure = "dbo.GetJob";
    private const string GetJobListProcedure = "dbo.GetJobList";
    private const string GetAllSkillsProcedure = "dbo.GetAllSkills";

    public async Task<CoreModels.Job?> GetJob(Guid jobId, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);

        var command = new CommandDefinition(
            GetJobProcedure,
            new { JobId = jobId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        // The procedure returns three result sets: the job, its titles, then its skills.
        await using var results = await connection.QueryMultipleAsync(command);

        var job = await results.ReadSingleOrDefaultAsync<DataModels.Job>();
        if (job is null)
        {
            return null;
        }

        var titles = (await results.ReadAsync<TitleRow>()).Select(row => new DataModels.Title
        {
            Id = row.Id,
            TitleName = row.Title,
            StartYear = row.StartYear,
            EndYear = row.EndYear,
            Details = row.Details,
            BulletPoints = row.BulletPoints
        });

        var skills = (await results.ReadAsync<JobSkillRow>()).Select(row => new DataModels.Skill
        {
            Id = row.SkillId,
            Name = row.Name,
            Type = row.Type
        });

        return WorkExperienceAdapter.ToJob(job, titles, skills);
    }

    public async Task<IEnumerable<CoreModels.ListJob>> GetJobList(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);

        var command = new CommandDefinition(
            GetJobListProcedure,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var rows = await connection.QueryAsync<ListJobRow>(command);

        return rows.Select(row => new CoreModels.ListJob
        {
            Id = row.Id,
            StartYear = row.StartYear,
            EndYear = row.EndYear,
            Company = row.Company,
            CurrentCompanyName = row.CurrentCompanyName,
            // A job with no titles yields NULL from the procedure's OUTER APPLY.
            Title = row.Title ?? string.Empty
        }).ToList();
    }

    public async Task<IEnumerable<CoreModels.Skill>> GetSkills(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);

        var command = new CommandDefinition(
            GetAllSkillsProcedure,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var rows = await connection.QueryAsync<SkillRow>(command);

        return rows.Select(row => new CoreModels.Skill
        {
            Id = row.Id,
            Name = row.Name,
            Type = (SkillType)row.Type
        }).ToList();
    }

    // Row types mirror the stored procedures' column names and SQL types so Dapper can map them by name.
    private sealed record TitleRow(Guid Id, string Title, int StartYear, int EndYear, string Details, string BulletPoints);

    private sealed record JobSkillRow(Guid SkillId, string Name, byte Type);

    private sealed record ListJobRow(Guid Id, int StartYear, int EndYear, string Company, string CurrentCompanyName, string? Title);

    private sealed record SkillRow(Guid Id, string Name, byte Type);
}