using FluentAssertions;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Errors;
using TaskManager.Domain.Exceptions;
using Xunit;

namespace TaskManager.UnitTests.Domain;

public class TaskItemTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateTaskInPendingStatus()
    {
        // Arrange
        var title = "Test Task";
        var description = "Test Description";

        // Act
        var task = new TaskItem(title, description);

        // Assert
        task.Title.Should().Be(title);
        task.Description.Should().Be(description);
        task.Status.Should().Be(TaskItemStatus.Pending);
        task.CreatedAt.Should().BeBefore(DateTime.UtcNow.AddSeconds(1));
    }

    [Fact]
    public void Constructor_WithEmptyTitle_ShouldThrowDomainException()
    {
        // Arrange
        var title = "";

        // Act
        Action act = () => new TaskItem(title, "Description");

        // Assert
        act.Should().Throw<DomainException>()
           .Which.Error.Code.Should().Be(TaskErrors.TitleRequired.Code);
    }

    [Fact]
    public void UpdateToInProgress_FromPending_ShouldSucceed()
    {
        // Arrange
        var task = new TaskItem("Title", "Description");

        // Act
        task.UpdateToInProgress();

        // Assert
        task.Status.Should().Be(TaskItemStatus.InProgress);
        task.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void UpdateToDone_FromInProgress_ShouldSucceed()
    {
        // Arrange
        var task = new TaskItem("Title", "Description");
        task.UpdateToInProgress();

        // Act
        task.UpdateToDone();

        // Assert
        task.Status.Should().Be(TaskItemStatus.Done);
    }

    [Fact]
    public void UpdateToDone_FromPending_ShouldThrowDomainException()
    {
        // Arrange
        var task = new TaskItem("Title", "Description");

        // Act
        Action act = () => task.UpdateToDone();

        // Assert
        act.Should().Throw<DomainException>()
           .Which.Error.Code.Should().Be(TaskErrors.InvalidStatusTransition.Code);
    }

    [Fact]
    public void Update_WhenStatusIsDone_ShouldThrowDomainException()
    {
        // Arrange
        var task = new TaskItem("Title", "Description");
        task.UpdateToInProgress();
        task.UpdateToDone();

        // Act
        Action act = () => task.Update("New Title", "New Description");

        // Assert
        act.Should().Throw<DomainException>()
           .Which.Error.Code.Should().Be(TaskErrors.DoneTaskImmutable.Code);
    }
}
