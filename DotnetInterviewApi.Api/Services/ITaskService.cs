using DotnetInterviewApi.Api.Dtos;
using DotnetInterviewApi.Api.Models;

namespace DotnetInterviewApi.Api.Services;

public interface ITaskService
{
    List<TaskItem> GetAll();

    TaskItem? GetById(int id);

    TaskItem Create(CreateTaskDto taskDto);

    bool Update(int id, UpdateTaskDto updatedTaskDto);

    bool Delete(int id);
}