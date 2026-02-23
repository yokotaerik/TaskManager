using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Strategies;

public class PendingToInProgressStrategy : ITaskStatusStrategy
{
    public bool CanHandle(TaskItemStatus current, TaskItemStatus next) =>
        current == TaskItemStatus.Pending && next == TaskItemStatus.InProgress;

    public void Execute(TaskItem task)
    {
        task.UpdateToInProgress();
    }
}
