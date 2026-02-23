using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

public record TransitionStatusRequestDto(
    TaskItemStatus NextStatus
);
