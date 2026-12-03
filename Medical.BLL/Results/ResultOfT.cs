namespace Medical.BLL.Results;

/// <summary>Represents the outcome of a business operation that returns a DTO.</summary>
public class Result<T> : Result
{
    public T? Data { get; init; }

    public static Result<T> Success(T data, string successMessage = "") => new()
    {
        IsSuccess = true,
        Data = data,
        SuccessMessage = successMessage
    };

    public new static Result<T> Failure(
        string errorMessage,
        object? failureReason = null,
        string key = "") => new()
    {
        IsSuccess = false,
        ErrorMessage = errorMessage,
        FailureReason = failureReason,
        Key = key
    };
}
