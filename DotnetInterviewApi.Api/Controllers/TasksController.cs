using DotnetInterviewApi.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace DotnetInterviewApi.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> Tasks =
    [
        new TaskItem
        {
            Id = 1,
            Title = "Estudar C#",
            Description = "Revisar classes, tipos e nullable reference types",
            IsCompleted = false
        },
        new TaskItem
        {
            Id = 2,
            Title = "Criar API .NET",
            Description = "Criar primeiro endpoint usando ASP.NET Core",
            IsCompleted = true
        }
    ];

    [HttpGet]
    public ActionResult<List<TaskItem>> GetAll()
    {
        return Ok(Tasks);
    }

    [HttpGet("{id}")]
    public ActionResult<TaskItem> GetById(int id)
    {
        var task = Tasks.FirstOrDefault(task => task.Id == id);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskItem> Create(TaskItem task)
    {
        task.Id = Tasks.Max(task => task.Id) + 1;
        task.CreatedAt = DateTime.Now;

        Tasks.Add(task);

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem updatedTask)
    {
        var task = Tasks.FirstOrDefault(task => task.Id == id);

        if (task is null)
        {
            return NotFound();
        }

        task.Title = updatedTask.Title;
        task.Description = updatedTask.Description;
        task.IsCompleted = updatedTask.IsCompleted;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var task = Tasks.FirstOrDefault(task => task.Id == id);

        if (task is null)
        {
            return NotFound();
        }

        Tasks.Remove(task);

        return NoContent();
    }
}