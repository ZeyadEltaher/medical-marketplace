namespace Medical.BLL.Results;

/// <summary>Outcome of a business operation that returns a DTO.</summary>
public class Result<T> : Result
{
    public T? Data { get; init; }
    public T? Model => Data;

    public static Result<T> Success(T data, string successMessage = "", bool isSeller = false, bool isBuyer = false) => new()
    {
        IsSuccess = true, Data = data, SuccessMessage = successMessage, IsSeller = isSeller, IsBuyer = isBuyer
    };

    public new static Result<T> Failure(string errorMessage, object? failureReason = null, string key = "", string? requestId = null) => new()
    {
        IsSuccess = false, ErrorMessage = errorMessage, FailureReason = failureReason, Key = key, RequestId = requestId
    };

    public new static Result<T> Failure(string key, string errorMessage, object? failureReason = null) => new()
    {
        IsSuccess = false, Key = key, ErrorMessage = errorMessage, FailureReason = failureReason
    };

    public new static Result<T> ValidationFailure(Dictionary<string, List<string>> errors) => new()
    {
        IsSuccess = false,
        Errors = errors
    };
}
