using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

public record TaskResponseDto(
    Guid Id,
    string Title,
    string Description,
    TaskItemStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
