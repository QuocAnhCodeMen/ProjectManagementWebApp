using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManage.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;
        public TaskService(
            ITaskRepository taskRepository, 
            IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }
        public async Task<bool> AddTaskToProjectAsync(int ProjectId, TaskCreateDto createDto)
        {
            var task = _mapper.Map<Domain.Entities.Task>(createDto);
            task.Id = 0;
            var res = await _taskRepository.AddTaskToProjectAsync(ProjectId, task);
            return res;
        }

        public async Task<bool> RemoveTaskFromProjectAsync(int ProjectId, int TaskId)
        {
            return  await _taskRepository.RemoveTaskFromProjectAsync(ProjectId, TaskId);
        }

        public async Task<IEnumerable<TaskListDto>?> GetAllTasksInProjectAsync(int ProjectId)
        {
            var tasks = await _taskRepository.GetAllTasksInProjectAsync(ProjectId);
            var tasksDto = _mapper.Map<List<TaskListDto>>(tasks);
            return tasksDto;
        }

        public async Task<TaskDetailDto?> GetTaskAsync(int TaskId)
        {
            var task = await _taskRepository.GetTaskAsync(TaskId);
            var taskDetail = _mapper.Map<TaskDetailDto>(task);
            return taskDetail;
        }

        public async Task<bool> UpdateTaskAsync(int TaskId, TaskUpdateDto updateDto)
        {
            var task = _mapper.Map<Domain.Entities.Task>(updateDto);
            var res = await _taskRepository.UpdateTaskAsync(TaskId, task);
            return res;
        }
    }
}
