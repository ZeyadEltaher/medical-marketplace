namespace Medical.BLL.Results;

/// <summary>Outcome of a business operation without a returned DTO.</summary>
public class Result
{
    public bool IsSuccess { get; init; }
    public bool IsCompleted => IsSuccess;
    public string Key { get; init; } = string.Empty;
    public string ErrorKey => Key;
    public string ErrorMessage { get; init; } = string.Empty;
    public string SuccessMessage { get; init; } = string.Empty;
    public object? FailureReason { get; init; }
    public Dictionary<string, List<string>>? Errors { get; init; }
    public string? UserId { get; init; }
    public string? Token { get; init; }
    public string? LicenseId { get; init; }
    public string? RequestId { get; init; }
    public string? ReturnUrl { get; init; }
    public string? ModelId { get; init; }
    public bool IsSeller { get; init; }
    public bool IsBuyer { get; init; }

    public static Result Success(
        string successMessage = "",
        string? userId = null,
        string? token = null,
        string? licenseId = null,
        string? requestId = null,
        string? returnUrl = null,
        string? modelId = null) => new()
    {
        IsSuccess = true, SuccessMessage = successMessage, UserId = userId, Token = token,
        LicenseId = licenseId, RequestId = requestId, ReturnUrl = returnUrl, ModelId = modelId
    };

    public static Result Failure(string errorMessage, object? failureReason = null, string key = "", string? requestId = null) => new()
    {
        IsSuccess = false, ErrorMessage = errorMessage, FailureReason = failureReason, Key = key, RequestId = requestId
    };

    public static Result Failure(string key, string errorMessage, object? failureReason = null) => new()
    {
        IsSuccess = false, Key = key, ErrorMessage = errorMessage, FailureReason = failureReason
    };

    public static Result ValidationFailure(Dictionary<string, List<string>> errors) => new()
    {
        IsSuccess = false, Errors = errors
    };
}
