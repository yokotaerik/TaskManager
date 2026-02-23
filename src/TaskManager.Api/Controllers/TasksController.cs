using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Enums;

namespace TaskManager.Api.Controllers;

/// <summary>
/// Controller for managing task items.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TasksController : ApiControllerBase
{
    private readonly ITaskService _service;

    public TasksController(ITaskService service)
    {
        _service = service;
    }

    /// <summary>
    /// Retrieves a specific task by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the task.</param>
    /// <returns>The task details if found; otherwise, a 404 Not Found response.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id) => ProcessResult(await _service.GetByIdAsync(id));

    /// <summary>
    /// Retrieves a paged list of tasks with optional filtering by status or keyword.
    /// </summary>
    /// <param name="request">The filtering and pagination parameters.</param>
    /// <returns>A paged list of tasks matching the criteria.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<TaskResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged([FromQuery] GetTasksRequestDto request)
        => ProcessResult(await _service.GetPagedAsync(request));

    /// <summary>
    /// Creates a new task with 'Pending' status.
    /// </summary>
    /// <param name="request">The data required to create a task.</param>
    /// <returns>The newly created task details.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateTaskRequestDto request)
    {
        var result = await _service.CreateAsync(request);
        if (result.IsSuccess)
            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);

        return ProcessResult(result);
    }

    /// <summary>
    /// Updates the title and description of an existing task.
    /// </summary>
    /// <remarks>
    /// Tasks in 'Done' status cannot be updated.
    /// </remarks>
    /// <param name="id">The unique identifier of the task to update.</param>
    /// <param name="request">The updated task details.</param>
    /// <returns>The updated task details.</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, UpdateTaskRequestDto request) => ProcessResult(await _service.UpdateAsync(id, request));

    /// <summary>
    /// Transitions a task to the next status in the flow: Pending -> InProgress -> Done.
    /// </summary>
    /// <remarks>
    /// Only linear transitions are allowed. Status regression or skipping is blocked.
    /// </remarks>
    /// <param name="id">The unique identifier of the task.</param>
    /// <param name="request">The target status for the transition.</param>
    /// <returns>The updated task with the new status.</returns>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TransitionStatus(Guid id, TransitionStatusRequestDto request) => ProcessResult(await _service.TransitionStatusAsync(id, request.NextStatus));

    /// <summary>
    /// Deletes a task by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the task to delete.</param>
    /// <returns>A 204 No Content response if successful.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id) => ProcessResult(await _service.DeleteAsync(id));
}
