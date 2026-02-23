using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

public record GetTasksRequestDto(
    int PageNumber = 1,
    int PageSize = 10,
    TaskItemStatus? Status = null,
    string? Keyword = null
);
