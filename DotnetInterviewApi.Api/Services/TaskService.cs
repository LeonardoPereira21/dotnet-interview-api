using DotnetInterviewApi.Api.Dtos;
using DotnetInterviewApi.Api.Models;
using DotnetInterviewApi.Api.Repositories;

namespace DotnetInterviewApi.Api.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public List<TaskItem> GetAll()
    {
        return _taskRepository.GetAll();
    }

    public TaskItem? GetById(int id)
    {
        return _taskRepository.GetById(id);
    }

    public TaskItem Create(CreateTaskDto taskDto)
    {
        var task = new TaskItem
        {
            Title = taskDto.Title,
            Description = taskDto.Description,
            IsCompleted = taskDto.IsCompleted
        };

        return _taskRepository.Create(task);
    }

    public bool Update(int id, UpdateTaskDto updatedTaskDto)
    {
        var task = new TaskItem
        {
            Title = updatedTaskDto.Title,
            Description = updatedTaskDto.Description,
            IsCompleted = updatedTaskDto.IsCompleted
        };

        return _taskRepository.Update(id, task);
    }

    public bool Delete(int id)
    {
        return _taskRepository.Delete(id);
    }
}