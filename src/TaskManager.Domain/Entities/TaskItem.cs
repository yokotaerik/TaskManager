using TaskManager.Domain.Enums;
using TaskManager.Domain.Errors;
using TaskManager.Domain.Exceptions;

namespace TaskManager.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TaskItemStatus Status { get; private set; } = TaskItemStatus.Pending;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private TaskItem() { }

    public TaskItem(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException(TaskErrors.TitleRequired);

        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Status = TaskItemStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateToInProgress()
    {
        if (Status == TaskItemStatus.Done)
            throw new DomainException(TaskErrors.DoneTaskImmutable);

        if (Status != TaskItemStatus.Pending)
            throw new DomainException(TaskErrors.InvalidStatusTransition);

        Status = TaskItemStatus.InProgress;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateToDone()
    {
        if (Status == TaskItemStatus.Done)
            throw new DomainException(TaskErrors.DoneTaskImmutable);

        if (Status != TaskItemStatus.InProgress)
            throw new DomainException(TaskErrors.InvalidStatusTransition);

        Status = TaskItemStatus.Done;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(string title, string description)
    {
        if (Status == TaskItemStatus.Done)
            throw new DomainException(TaskErrors.DoneTaskImmutable);

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException(TaskErrors.TitleRequired);

        Title = title;
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }
}
