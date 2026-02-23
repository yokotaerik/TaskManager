using TaskManager.Domain.Enums;

namespace TaskManager.Application.Common;

public record Error(ErrorType Type, string Message)
{
    public static readonly Error None = new(ErrorType.None, string.Empty);

    public static Error NotFound(string entityName) => new(ErrorType.NotFound, $"{entityName} não encontrada.");
    public static Error BusinessRule(string message) => new(ErrorType.BusinessRule, $"Regra de Negócio: {message}");
    public static Error Validation(string message) => new(ErrorType.Validation, $"Erro de Validação: {message}");
}
