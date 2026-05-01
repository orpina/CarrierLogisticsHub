namespace CarrierLogisticsHub.Application.Common.Models;

/// <summary>
/// Represents the result of an operation with success/failure status
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public IEnumerable<string>? Errors { get; }

    protected Result(bool isSuccess, string? error, IEnumerable<string>? errors)
    {
        IsSuccess = isSuccess;
        Error = error;
        Errors = errors;
    }

    public static Result Success() => new(true, null, null);

    public static Result Failure(string error) => new(false, error, null);

    public static Result Failure(IEnumerable<string> errors) => new(false, null, errors);
}

/// <summary>
/// Represents the result of an operation with success/failure status and data
/// </summary>
public class Result<T> : Result
{
    public T? Data { get; }

    private Result(bool isSuccess, T? data, string? error, IEnumerable<string>? errors)
        : base(isSuccess, error, errors)
    {
        Data = data;
    }

    public static Result<T> Success(T value) => new(true, value, null, null);

    public new static Result<T> Failure(string error) => new(false, default, error, null);

    public new static Result<T> Failure(IEnumerable<string> errors) => new(false, default, null, errors);
}
