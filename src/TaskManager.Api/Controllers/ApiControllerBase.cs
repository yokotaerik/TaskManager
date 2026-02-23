using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Common;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Errors;

namespace TaskManager.Api.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult ProcessResult(Result result)
    {
        if (result.IsSuccess) return Ok();

        return MapErrorToResponse(result.Error!);
    }

    protected IActionResult ProcessResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Ok(result.Value);

        return MapErrorToResponse(result.Error!);
    }

    private IActionResult MapErrorToResponse(DomainError error)
    {
        var responseBody = new { error.Code, error.Message };

        return error.Type switch
        {
            ErrorType.NotFound => NotFound(responseBody),
            ErrorType.Validation => BadRequest(responseBody),
            ErrorType.BusinessRule => UnprocessableEntity(responseBody),
            _ => StatusCode(500, new { Code = "System.Error", Message = "Ocorreu um erro inesperado." })
        };
    }
}
