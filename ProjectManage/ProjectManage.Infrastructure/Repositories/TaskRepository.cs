using Microsoft.Extensions.Logging;
using ProjectManage.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using ProjectManage.Infrastructure.Data;

namespace ProjectManage.Infrastructure.Repositories
{
     enum LogState
    {
        Info,
        Error
    }
    
    public class TaskRepository(
        IProjectRepository _projectRepository,
        ILogger<TaskRepository> _logger,
        ProjectDbContext _projectDb) : ITaskRepository
    {
        public async Task<bool> AddTaskToProjectAsync(int ProjectId, Domain.Entities.Task task)
        {
            try
            {
                var projectExisting = await _projectRepository.GetProject(ProjectId);
                if (projectExisting is null) { return false; }
                var projectDetail = await _projectRepository.GetProjectDetail(ProjectId);
                var projectTasks = projectDetail!.Tasks;
                var isTaskExist = projectTasks.Any(t => t.Id == task.Id);
                if (isTaskExist)
                {
                    LogMessage(LogState.Error, "Task is Already Exist");
                    return false;
                }
                task.ProjectId = ProjectId;
                projectTasks.Add(task);
                LogMessage(LogState.Info, $"Add Task {task.Title} to Project: {ProjectId} ");
                await SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                LogMessage(LogState.Error, ex.Message);
                return false;

            }
           
        }

        public async Task<IEnumerable<Domain.Entities.Task>?> GetAllTasksInProjectAsync(int ProjectId)
        {
            try
            {
                var projectExisting = await _projectRepository.GetProject(ProjectId);
                if (projectExisting is null) { return null; }
                var projectDetail = await _projectRepository.GetProjectDetail(ProjectId);
                var projectTasks = projectDetail!.Tasks;
                return projectTasks;
            }
            catch(Exception ex) {
                
                LogMessage(LogState.Error,ex.Message);
                return null;
                
            }
            
        }

        public async Task<Domain.Entities.Task?> GetTaskAsync(int Id)
        {
            try
            {
                var task =  await _projectDb.Tasks.FindAsync(Id);
                if (task is null) {
                    LogMessage(LogState.Error, $"TaskID: {Id} not exist");
                    return null; 
                }
                return task;
            }
            catch (Exception ex) {
                LogMessage(LogState.Error, ex.Message);
                return null;
            }
          

        }

        public async Task<bool> RemoveTaskFromProjectAsync(int ProjectId, int TaskId)
        {
            try
            {
                var projectExisting = await _projectRepository.GetProject(ProjectId);
                if (projectExisting is null) { return false; }
                var projectDetail = await _projectRepository.GetProjectDetail(ProjectId);
                var projectTasks = projectDetail!.Tasks;
                var isTaskExist = projectTasks.Any(task => task.Id == TaskId);
                if (!isTaskExist) { return false; }
                var task = projectTasks.FirstOrDefault(task => task.Id == TaskId);
                projectTasks.Remove(task!);
                _projectDb.Tasks.Remove(task!);
                LogMessage(LogState.Info,$"Remove Task with Id: {ProjectId} from Project with Id: {TaskId}");
                await SaveChangesAsync();
                return true;
            }
            catch(Exception ex)
            {
                LogMessage(LogState.Error, ex.Message);
                return false;
            }
      

            
        }

        public async Task<bool> UpdateTaskAsync(int TaskId, Domain.Entities.Task task)
        {
            try
            {
                var existing = await GetTaskAsync(TaskId);
                if (existing is null) { return false; }
                    existing.Title = task.Title;
                    existing.Description = task.Description;
                    existing.Status = task.Status;
                    existing.Priority = task.Priority;
                    existing.StartDate = task.StartDate;
                    existing.DueDate = task.DueDate;
                await SaveChangesAsync();
                return true;
            }
            catch(Exception ex)
            {
                LogMessage(LogState.Error, ex.Message);
                return false;
            }

        }
       
        public async Task<int> SaveChangesAsync()
        {
            try
            {
                var res = await _projectDb.SaveChangesAsync();
                LogMessage(LogState.Info, "TaskRepo Update Database");
                return res;
            }
            catch (Exception ex)
            {
                LogMessage(LogState.Error, ex.Message);
                return -1;
            }


        }

      
        private void LogMessage(LogState logState, string message)
        {
            if(logState is LogState.Error)
            {
                _logger.LogError("loi " + message);
            }
            else if(logState is LogState.Info)
            {
                _logger.LogInformation(message);
            }
        }
    }
}
