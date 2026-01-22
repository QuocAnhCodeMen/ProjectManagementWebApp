using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManage.Api.Base;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;

namespace ProjectManage.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }
        [HttpGet("{ProjectId}/Tasks")]
        public async Task<IActionResult> GetAllTaskInProject(int ProjectId)
        {
            var tasks = await _taskService.GetAllTasksInProjectAsync(ProjectId);
            return tasks is null
                ? ResponseEntity<string>.Fail("Get Task Data faild!!!")
                : ResponseEntity<List<TaskListDto>>.Ok(tasks.ToList(), "Get Task Data Success!!!");

        }
        [HttpGet("{TaskId}")]
        public async Task<IActionResult> GetTaskDetail(int TaskId)
        {
            var task = await _taskService.GetTaskAsync(TaskId);
            return task is null
                ? ResponseEntity<string>.Fail($"Faild to get Task with Id: {TaskId}")
                : ResponseEntity<TaskDetailDto>.Ok(task, $"Get Task with Id: {TaskId} Success!!!");
        }
        [HttpPost("{ProjectId}/Task")]
        public async Task<IActionResult> AddTaskToProject(int ProjectId, [FromBody] TaskCreateDto createDto)
        {
            var res = await _taskService.AddTaskToProjectAsync(ProjectId, createDto);
            return res
                ? ResponseEntity<string>.Ok("Add Task to Project Success!!!")
                : ResponseEntity<string>.Fail("Add Task to Project Faild");

        }
        [HttpPut("{TaskId}")]
        public async Task<IActionResult> UpdateTask(int TaskId, [FromBody] TaskUpdateDto updateDto)
        {
           
            var res = await _taskService.UpdateTaskAsync(TaskId, updateDto);
            return res
                ? ResponseEntity<string>.Ok("Update Task Success!!!")
                : ResponseEntity<string>.Fail("Update Task Faild!!! ");
        }
        [HttpDelete("{ProjectId}/Tasks/{TaskId}")]
        public async Task<IActionResult> DeleteTask(int TaskId, int ProjectId)
        {

            var res = await _taskService.RemoveTaskFromProjectAsync(ProjectId, TaskId);
            return res
                ? ResponseEntity<string>.Ok("Delete Task Success!!!")
                : ResponseEntity<string>.Fail("Delete Task Faild!!! ");
        }
    }
}
