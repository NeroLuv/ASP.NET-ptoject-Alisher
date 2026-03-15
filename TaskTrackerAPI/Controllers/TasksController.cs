using Microsoft.AspNetCore.Mvc;
using TaskTrackerAPI.Models;
using TaskTrackerAPI.Services;

namespace TaskTrackerAPI.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskRepository repository, ILogger<TasksController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // GET /api/tasks
    [HttpGet]
    public IActionResult GetAll() => Ok(_repository.GetAll());

    // POST /api/tasks/bug
    [HttpPost("bug")]
    public IActionResult CreateBug([FromBody] CreateBugRequest request)
    {
        var task = new BugReportTask
        {
            Title = request.Title,
            SeverityLevel = request.SeverityLevel
        };

        task.OnTaskCompleted += t => _logger.LogInformation("Bug task completed: {Id}", t.Id);

        _repository.Add(task);
        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    // PUT /api/tasks/{id}/complete
    [HttpPut("{id:guid}/complete")]
    public IActionResult Complete(Guid id)
    {
        var task = _repository.GetById(id);
        if (task is null) return NotFound();

        task.CompleteTask();
        return NoContent();
    }
}

public record CreateBugRequest(string Title, SeverityLevel SeverityLevel);
