namespace Medical.BLL.Results;

/// <summary>Represents the outcome of a business operation that does not return data.</summary>
public class Result
{
    public bool IsSuccess { get; init; }
    public bool IsCompleted => IsSuccess;
    public string Key { get; init; } = string.Empty;
    public string ErrorMessage { get; init; } = string.Empty;
    public string SuccessMessage { get; init; } = string.Empty;
    public object? FailureReason { get; init; }
    public Dictionary<string, List<string>>? Errors { get; init; }

    public static Result Success(string successMessage = "") => new()
    {
        IsSuccess = true,
        SuccessMessage = successMessage
    };

    public static Result Failure(
        string errorMessage,
        object? failureReason = null,
        string key = "") => new()
    {
        IsSuccess = false,
        ErrorMessage = errorMessage,
        FailureReason = failureReason,
        Key = key
    };

    public static Result ValidationFailure(Dictionary<string, List<string>> errors) => new()
    {
        IsSuccess = false,
        Errors = errors
    };
}
