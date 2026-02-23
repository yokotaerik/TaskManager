using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Strategies;

public interface ITaskStatusStrategy
{
    bool CanHandle(TaskItemStatus current, TaskItemStatus next);
    void Execute(TaskItem task);
}
