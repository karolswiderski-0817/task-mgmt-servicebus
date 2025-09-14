using TaskService.Domain.Entities;
using Xunit;

namespace TaskService.Tests.Domain;

public class TaskItemTests
{
    [Fact]
    public void ValidTransition_NotStarted_To_InProgress()
    {
        var task = new TaskItem { Name = "Test" };
        var result = task.TryUpdateStatus(TaskStatus.InProgress, out var error);
        Assert.True(result);
        Assert.Null(error);
    }
}
