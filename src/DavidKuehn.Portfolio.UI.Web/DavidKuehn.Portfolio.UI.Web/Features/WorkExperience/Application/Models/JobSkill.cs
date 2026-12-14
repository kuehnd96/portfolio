namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Application.Models;

/// <summary>
/// A skill used at a job.
/// </summary>
public sealed record JobSkill(Guid Id, string Name, SkillType Type);