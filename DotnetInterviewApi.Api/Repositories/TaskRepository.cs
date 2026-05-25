using DotnetInterviewApi.Api.Models;

namespace DotnetInterviewApi.Api.Repositories;

public class TaskRepository : ITaskRepository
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

    public List<TaskItem> GetAll()
    {
        return Tasks;
    }

    public TaskItem? GetById(int id)
    {
        return Tasks.FirstOrDefault(task => task.Id == id);
    }

    public TaskItem Create(TaskItem task)
    {
        task.Id = Tasks.Count == 0 ? 1 : Tasks.Max(task => task.Id) + 1;
        task.CreatedAt = DateTime.Now;

        Tasks.Add(task);

        return task;
    }

    public bool Update(int id, TaskItem updatedTask)
    {
        var task = GetById(id);

        if (task is null)
        {
            return false;
        }

        task.Title = updatedTask.Title;
        task.Description = updatedTask.Description;
        task.IsCompleted = updatedTask.IsCompleted;

        return true;
    }

    public bool Delete(int id)
    {
        var task = GetById(id);

        if (task is null)
        {
            return false;
        }

        Tasks.Remove(task);

        return true;
    }
}