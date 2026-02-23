namespace TaskManager.Domain.Enums;

public enum ErrorType
{
    None = 0,
    NotFound = 1,
    Validation = 2,
    BusinessRule = 3,
    Conflict = 4,
    InternalError = 5
}
