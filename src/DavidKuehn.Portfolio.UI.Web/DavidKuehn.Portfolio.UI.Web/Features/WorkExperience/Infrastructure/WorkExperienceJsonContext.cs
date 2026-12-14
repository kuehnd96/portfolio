using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure.Contracts;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DavidKuehn.Portfolio.UI.Web.Features.WorkExperience.Infrastructure;

/// <summary>
/// Source-generated serializer for the work experience API responses (camelCase web defaults).
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(IReadOnlyList<JobListItemResponse>))]
[JsonSerializable(typeof(JobResponse))]
internal sealed partial class WorkExperienceJsonContext : JsonSerializerContext
{
}