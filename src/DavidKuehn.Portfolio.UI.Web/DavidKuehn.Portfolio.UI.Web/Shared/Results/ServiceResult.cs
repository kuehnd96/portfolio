using System.Diagnostics.CodeAnalysis;

namespace DavidKuehn.Portfolio.UI.Web.Shared.Results;

/// <summary>
/// Result of a UI service call. Expected failures (not found, API unavailable) are
/// returned as a status instead of thrown.
/// </summary>
public sealed record ServiceResult<T>
{
    private ServiceResult(ServiceResultStatus status, T? value, string? errorMessage)
    {
        Status = status;
        Value = value;
        ErrorMessage = errorMessage;
    }

    public ServiceResultStatus Status { get; }

    public T? Value { get; }

    public string? ErrorMessage { get; }

    [MemberNotNullWhen(true, nameof(Value))]
    public bool IsSuccess => Status == ServiceResultStatus.Ok;

    public static ServiceResult<T> Success(T value) => new(ServiceResultStatus.Ok, value, null);

    public static ServiceResult<T> NotFound(string errorMessage) => new(ServiceResultStatus.NotFound, default, errorMessage);

    public static ServiceResult<T> Error(string errorMessage) => new(ServiceResultStatus.Error, default, errorMessage);
}