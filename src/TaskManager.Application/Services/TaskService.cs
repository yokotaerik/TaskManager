using AutoMapper;
using TaskManager.Application.Common;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Strategies;
using TaskManager.Domain.Errors;
using TaskManager.Domain.Models;

namespace TaskManager.Application.Services;

public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IEnumerable<ITaskStatusStrategy> _strategies;

    public TaskService(IUnitOfWork unitOfWork, IMapper mapper, IEnumerable<ITaskStatusStrategy> strategies)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _strategies = strategies;
    }

    public async Task<Result<TaskResponseDto>> GetByIdAsync(Guid id)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id);
        if (task == null)
            return Result<TaskResponseDto>.Failure(TaskErrors.NotFound);

        return Result<TaskResponseDto>.Success(_mapper.Map<TaskResponseDto>(task));
    }

    public async Task<Result<PagedResultDto<TaskResponseDto>>> GetPagedAsync(GetTasksRequestDto request)
    {
        var filter = new TaskFilter(request.PageNumber, request.PageSize, request.Status, request.Keyword);
        var (items, totalCount) = await _unitOfWork.Tasks.GetPagedAsync(filter);
        
        var dtos = _mapper.Map<IEnumerable<TaskResponseDto>>(items);
        var result = new PagedResultDto<TaskResponseDto>(dtos, totalCount, request.PageNumber, request.PageSize);

        return Result<PagedResultDto<TaskResponseDto>>.Success(result);
    }

    public async Task<Result<TaskResponseDto>> CreateAsync(CreateTaskRequestDto request)
    {
        var task = new TaskItem(request.Title, request.Description);
        await _unitOfWork.Tasks.AddAsync(task);
        await _unitOfWork.SaveChangesAsync();
        
        return Result<TaskResponseDto>.Success(_mapper.Map<TaskResponseDto>(task));
    }

    public async Task<Result<TaskResponseDto>> UpdateAsync(Guid id, UpdateTaskRequestDto request)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id);
        if (task == null)
            return Result<TaskResponseDto>.Failure(TaskErrors.NotFound);

        task.Update(request.Title, request.Description);
        await _unitOfWork.Tasks.UpdateAsync(task);
        await _unitOfWork.SaveChangesAsync();
        
        return Result<TaskResponseDto>.Success(_mapper.Map<TaskResponseDto>(task));
    }

    public async Task<Result<TaskResponseDto>> TransitionStatusAsync(Guid id, TaskItemStatus nextStatus)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id);
        if (task == null)
            return Result<TaskResponseDto>.Failure(TaskErrors.NotFound);

        var strategy = _strategies.FirstOrDefault(s => s.CanHandle(task.Status, nextStatus));
        if (strategy == null)
            return Result<TaskResponseDto>.Failure(TaskErrors.InvalidStatusTransition);

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            strategy.Execute(task);
            await _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<TaskResponseDto>.Success(_mapper.Map<TaskResponseDto>(task));
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackAsync();
            throw; 
        }
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id);
        if (task == null)
            return Result.Failure(TaskErrors.NotFound);

        await _unitOfWork.Tasks.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success();
    }
}
