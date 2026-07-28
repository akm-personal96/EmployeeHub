namespace EmployeeHub.Shared.Result;

public class Result
{
    public bool Success { get; protected set; }
    public string? Message { get; protected set; }
    public IEnumerable<string>? Errors { get; protected set; }

    protected Result(bool success, string? message = null, IEnumerable<string>? errors = null)
    {
        Success = success;
        Message = message;
        Errors = errors;
    }

    public static Result Ok(string? message = null) => new(true, message);
    public static Result Fail(string message, IEnumerable<string>? errors = null) => new(false, message, errors);
}

public class Result<T> : Result
{
    public T? Data { get; protected set; }

    protected Result(bool success, T? data, string? message = null, IEnumerable<string>? errors = null)
        : base(success, message, errors)
    {
        Data = data;
    }

    public static Result<T> Ok(T data, string? message = null) => new(true, data, message);
    public static new Result<T> Fail(string message, IEnumerable<string>? errors = null) => new(false, default, message, errors);
}
