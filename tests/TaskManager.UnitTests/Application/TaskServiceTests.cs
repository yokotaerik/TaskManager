using AutoMapper;
using FluentAssertions;
using Moq;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Models;
using TaskManager.Domain.Strategies;
using Xunit;

namespace TaskManager.UnitTests.Application;

public class TaskServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly List<ITaskStatusStrategy> _strategies;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        
        // Mock strategies
        var s1 = new Mock<ITaskStatusStrategy>();
        s1.Setup(s => s.CanHandle(TaskItemStatus.Pending, TaskItemStatus.InProgress)).Returns(true);
        s1.Setup(s => s.Execute(It.IsAny<TaskItem>())).Callback<TaskItem>(t => t.UpdateToInProgress());
        
        var s2 = new Mock<ITaskStatusStrategy>();
        s2.Setup(s => s.CanHandle(TaskItemStatus.InProgress, TaskItemStatus.Done)).Returns(true);
        s2.Setup(s => s.Execute(It.IsAny<TaskItem>())).Callback<TaskItem>(t => t.UpdateToDone());
        
        _strategies = new List<ITaskStatusStrategy> { s1.Object, s2.Object };
        _service = new TaskService(_uowMock.Object, _mapperMock.Object, _strategies);
    }

    [Fact]
    public async Task GetPagedAsync_ShouldReturnMappedResults()
    {
        // Arrange
        var request = new GetTasksRequestDto(1, 10, null, "test");
        var tasks = new List<TaskItem> { new TaskItem("Title", "Description") };
        var totalCount = 1;
        
        _uowMock.Setup(u => u.Tasks.GetPagedAsync(It.IsAny<TaskFilter>()))
                .ReturnsAsync((tasks, totalCount));
        
        _mapperMock.Setup(m => m.Map<IEnumerable<TaskResponseDto>>(It.IsAny<IEnumerable<TaskItem>>()))
                   .Returns(new List<TaskResponseDto> { new TaskResponseDto(Guid.NewGuid(), "Title", "Description", TaskItemStatus.Pending, DateTime.UtcNow, null) });

        // Act
        var result = await _service.GetPagedAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(1);
        result.Value.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddAndSaveTask()
    {
        // Arrange
        var request = new CreateTaskRequestDto("New Task", "Description");
        _uowMock.Setup(u => u.Tasks.AddAsync(It.IsAny<TaskItem>())).Returns(System.Threading.Tasks.Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _uowMock.Verify(u => u.Tasks.AddAsync(It.IsAny<TaskItem>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task TransitionStatusAsync_ShouldCommitOnSuccess()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var task = new TaskItem("Title", "Description");
        _uowMock.Setup(u => u.Tasks.GetByIdAsync(taskId)).ReturnsAsync(task);
        _uowMock.Setup(u => u.BeginTransactionAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);
        _uowMock.Setup(u => u.CommitAsync()).Returns(System.Threading.Tasks.Task.CompletedTask);

        // Act
        var result = await _service.TransitionStatusAsync(taskId, TaskItemStatus.InProgress);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _uowMock.Verify(u => u.BeginTransactionAsync(), Times.Once);
        _uowMock.Verify(u => u.CommitAsync(), Times.Once);
        _uowMock.Verify(u => u.Tasks.UpdateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task TransitionStatusAsync_WhenStrategyNotFound_ShouldReturnFailure()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var task = new TaskItem("Title", "Description");
        _uowMock.Setup(u => u.Tasks.GetByIdAsync(taskId)).ReturnsAsync(task);

        // Act
        var result = await _service.TransitionStatusAsync(taskId, TaskItemStatus.Done); // Pending -> Done should fail

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Task.InvalidTransition");
    }
}
