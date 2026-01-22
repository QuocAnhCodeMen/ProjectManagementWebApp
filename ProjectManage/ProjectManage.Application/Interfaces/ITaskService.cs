using ProjectManage.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskListDto>?> GetAllTasksInProjectAsync(int ProjectId);
        Task<TaskDetailDto?> GetTaskAsync(int TaskId);
        Task<bool> AddTaskToProjectAsync(int ProjectId, TaskCreateDto createDto);
        Task<bool> UpdateTaskAsync(int TaskId, TaskUpdateDto updateDto);
        Task<bool> RemoveTaskFromProjectAsync(int ProjectId, int TaskId);

    }
}
