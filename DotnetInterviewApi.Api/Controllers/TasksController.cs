using DotnetInterviewApi.Api.Dtos;
using DotnetInterviewApi.Api.Models;
using DotnetInterviewApi.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotnetInterviewApi.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public ActionResult<List<TaskItem>> GetAll()
    {
        var tasks = _taskService.GetAll();

        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public ActionResult<TaskItem> GetById(int id)
    {
        var task = _taskService.GetById(id);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskItem> Create(CreateTaskDto taskDto)
    {
        var createdTask = _taskService.Create(taskDto);

        return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, UpdateTaskDto updatedTaskDto)
    {
        var wasUpdated = _taskService.Update(id, updatedTaskDto);

        if (!wasUpdated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var wasDeleted = _taskService.Delete(id);

        if (!wasDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}