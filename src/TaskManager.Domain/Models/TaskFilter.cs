using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Models;

public record TaskFilter(
    int PageNumber = 1,
    int PageSize = 10,
    TaskItemStatus? Status = null,
    string? Keyword = null
);
