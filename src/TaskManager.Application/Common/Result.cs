using TaskManager.Domain.Enums;
using TaskManager.Domain.Errors;

namespace TaskManager.Application.Common;

public class Result
{
    public bool IsSuccess { get; }
    public DomainError? Error { get; }
    public bool IsFailure => !IsSuccess;

    protected Result(bool isSuccess, DomainError? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, null);
    public static Result Failure(DomainError error) => new(false, error);
}

public class Result<TValue> : Result
{
    private readonly TValue? _value;

    protected Result(TValue? value, bool isSuccess, DomainError? error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    public TValue Value => IsSuccess 
        ? _value! 
        : throw new InvalidOperationException("Error on acess error value");

    public static Result<TValue> Success(TValue value) => new(value, true, null);
    public static new Result<TValue> Failure(DomainError error) => new(default, false, error);
}
