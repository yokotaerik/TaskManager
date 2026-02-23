namespace TaskManager.Application.DTOs;

public record UpdateTaskRequestDto(
    string Title,
    string Description
);
