public record Result(bool Success, string? Error = null, int StatusCode = 200)
{
    public static Result Ok() => new(true);
    public static Result Fail(string error, int status = 400) => new(false, error, status);
}

public record Result<T>(bool Success, T? Value = default, string? Error = null, int StatusCode = 200)
{
    public static Result<T> Ok(T value) => new(true, value);
    public static Result<T> Fail(string error, int code = 400) => new(false, default, error, code);
}