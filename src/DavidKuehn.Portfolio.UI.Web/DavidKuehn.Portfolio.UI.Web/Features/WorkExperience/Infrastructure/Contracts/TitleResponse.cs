namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure.Contracts;

/// <summary>
/// JSON shape of a title within <see cref="JobResponse"/>.
/// </summary>
/// <param name="BulletPoints">Bullet points as one string, one per line.</param>
internal sealed record TitleResponse(
    Guid Id,
    string TitleName,
    int StartYear,
    int EndYear,
    string? Details,
    string? BulletPoints);