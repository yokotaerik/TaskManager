namespace TaskManager.Application.DTOs;

public record CreateTaskRequestDto(
    string Title,
    string Description
);
