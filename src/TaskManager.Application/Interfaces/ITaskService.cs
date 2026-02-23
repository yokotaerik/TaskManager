using TaskManager.Application.DTOs;
using TaskManager.Domain.Enums;
using TaskManager.Application.Common;

namespace TaskManager.Application.Interfaces;

public interface ITaskService
{
    Task<Result<TaskResponseDto>> GetByIdAsync(Guid id);
    Task<Result<PagedResultDto<TaskResponseDto>>> GetPagedAsync(GetTasksRequestDto request);
    Task<Result<TaskResponseDto>> CreateAsync(CreateTaskRequestDto request);
    Task<Result<TaskResponseDto>> UpdateAsync(Guid id, UpdateTaskRequestDto request);
    Task<Result<TaskResponseDto>> TransitionStatusAsync(Guid id, TaskItemStatus nextStatus);
    Task<Result> DeleteAsync(Guid id);
}
