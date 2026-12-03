namespace KochetovStreaming.Services;

public enum ResultStatus { Ok, NotFound, BadRequest, Conflict }

public class ServiceResult
{
    public ResultStatus Status { get; init; }
    public string? Message { get; init; }
    public bool IsOk => Status == ResultStatus.Ok;

    public static ServiceResult Ok() => new() { Status = ResultStatus.Ok };
    public static ServiceResult NotFound(string? message = null) => new() { Status = ResultStatus.NotFound, Message = message };
    public static ServiceResult BadRequest(string? message = null) => new() { Status = ResultStatus.BadRequest, Message = message };
    public static ServiceResult Conflict(string? message = null) => new() { Status = ResultStatus.Conflict, Message = message };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Value { get; init; }

    public static ServiceResult<T> Ok(T value) => new() { Status = ResultStatus.Ok, Value = value };
    public new static ServiceResult<T> NotFound(string? message = null) => new() { Status = ResultStatus.NotFound, Message = message };
    public new static ServiceResult<T> BadRequest(string? message = null) => new() { Status = ResultStatus.BadRequest, Message = message };
    public new static ServiceResult<T> Conflict(string? message = null) => new() { Status = ResultStatus.Conflict, Message = message };
}
