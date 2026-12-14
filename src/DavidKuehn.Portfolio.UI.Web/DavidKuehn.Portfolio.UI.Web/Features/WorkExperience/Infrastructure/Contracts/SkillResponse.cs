namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure.Contracts;

/// <summary>
/// JSON shape of a skill within <see cref="JobResponse"/>.
/// </summary>
/// <param name="Type">The API's SkillType enum, serialized as a number.</param>
internal sealed record SkillResponse(Guid Id, string Name, int Type);