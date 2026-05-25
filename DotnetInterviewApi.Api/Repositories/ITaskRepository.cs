using DotnetInterviewApi.Api.Models;

namespace DotnetInterviewApi.Api.Repositories;

public interface ITaskRepository
{
    List<TaskItem> GetAll();

    TaskItem? GetById(int id);

    TaskItem Create(TaskItem task);

    bool Update(int id, TaskItem updatedTask);

    bool Delete(int id);
}