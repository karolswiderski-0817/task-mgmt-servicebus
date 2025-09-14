using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MediatR;
using TaskService.Application.Commands;
using TaskService.Domain.Entities;

namespace TaskService.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TasksController> _logger;

    public TasksController(IMediator mediator, ILogger<TasksController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Test endpoint to verify controller is working
    /// </summary>
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new { message = "Tasks controller is working!", timestamp = DateTime.UtcNow });
    }

    /// <summary>
    /// Creates a new task
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskItem), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<TaskItem>> CreateTask([FromBody] CreateTaskRequest request)
    {
        try
        {
            // Validate request
            if (request == null)
            {
                _logger.LogWarning("Create task request is null");
                return BadRequest("Request body is required");
            }

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                _logger.LogWarning("Task name is required");
                return BadRequest("Task name is required");
            }

            _logger.LogInformation("Creating task with name: {TaskName}", request.Name);

            var command = new CreateTaskCommand(request.Name, request.Description);
            var task = await _mediator.Send(command);
            
            _logger.LogInformation("Task created with ID: {TaskId}", task.Id);
            
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating task: {ErrorMessage}", ex.Message);
            return BadRequest($"Failed to create task: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets all tasks
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TaskItem>), 200)]
    public async Task<ActionResult<List<TaskItem>>> GetTasks()
    {
        try
        {
            var query = new GetTasksQuery();
            var tasks = await _mediator.Send(query);
            return Ok(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tasks");
            return StatusCode(500, "Failed to retrieve tasks");
        }
    }

    /// <summary>
    /// Gets a specific task by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskItem), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<TaskItem>> GetTask(int id)
    {
        try
        {
            var query = new GetTaskByIdQuery(id);
            var task = await _mediator.Send(query);
            
            if (task == null)
            {
                return NotFound($"Task with ID {id} not found");
            }
            
            return Ok(task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving task with ID: {TaskId}", id);
            return StatusCode(500, "Failed to retrieve task");
        }
    }

    /// <summary>
    /// Updates the status of a task
    /// </summary>
    [HttpPut("{id}/status")]
    [ProducesResponseType(typeof(TaskItem), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<TaskItem>> UpdateTaskStatus(int id, [FromBody] UpdateTaskStatusRequest request)
    {
        try
        {
            var command = new UpdateTaskStatusCommand(id, request.Status);
            var result = await _mediator.Send(command);
            
            if (!result.Success)
            {
                if (result.ErrorMessage?.Contains("not found") == true)
                {
                    return NotFound(result.ErrorMessage);
                }
                return BadRequest(result.ErrorMessage);
            }
            
            _logger.LogInformation("Task {TaskId} status updated to {Status}", id, request.Status);
            
            return Ok(result.Task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating task status for ID: {TaskId}", id);
            return StatusCode(500, "Failed to update task status");
        }
    }
}

public record CreateTaskRequest(string Name, string? Description);
public record UpdateTaskStatusRequest(Domain.Entities.TaskStatus Status);
