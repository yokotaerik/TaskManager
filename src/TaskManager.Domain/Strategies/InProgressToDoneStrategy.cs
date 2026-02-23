using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Strategies;

public class InProgressToDoneStrategy : ITaskStatusStrategy
{
    public bool CanHandle(TaskItemStatus current, TaskItemStatus next) =>
        current == TaskItemStatus.InProgress && next == TaskItemStatus.Done;

    public void Execute(TaskItem task)
    {
        task.UpdateToDone();
    }
}
