using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Domain.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<Entities.Task>?> GetAllTasksInProjectAsync(int ProjectId);
        Task<Entities.Task?> GetTaskAsync(int Id);
        Task<bool> AddTaskToProjectAsync(int  ProjectId, Entities.Task task);
        Task<bool> RemoveTaskFromProjectAsync(int ProjectId, int TaskId);
        Task<bool> UpdateTaskAsync(int TaskId, Entities.Task task);
    }
}
