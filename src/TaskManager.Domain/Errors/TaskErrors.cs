using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Errors;

public record DomainError(string Code, string Message, ErrorType Type);

public static class TaskErrors
{
    // Not Found Errors
    public static readonly DomainError NotFound = new("Task.NotFound", "The requested task was not found.", ErrorType.NotFound);

    // Business Rule Errors
    public static readonly DomainError DoneTaskImmutable = new("Task.DoneImmutable", "Completed tasks (Done) are considered closed and do not allow changes.", ErrorType.BusinessRule);
    public static readonly DomainError InvalidStatusTransition = new("Task.InvalidTransition", "The requested status transition is invalid in the linear flow (Pending -> InProgress -> Done).", ErrorType.BusinessRule);
    
    // Validation Errors
    public static readonly DomainError TitleRequired = new("Task.TitleRequired", "The task title is required and cannot be empty.", ErrorType.Validation);
}
