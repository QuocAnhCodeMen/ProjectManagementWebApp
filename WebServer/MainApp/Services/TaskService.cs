using WebServer.MainApp.Base;
using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Services
{
    public class TaskService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<TaskService> _logger;
        public TaskService(IHttpClientFactory httpClientFactory, ILogger<TaskService> logger)
        {
            _httpClient = httpClientFactory
                .CreateClient("ProjectManage");
            _logger = logger;
        }
        public async Task<List<TaskListDto>?> GetAllTaskInProject(int projectId)
        {
            try
            {
                var res = await _httpClient
                        .GetFromJsonAsync<ResponseEntity<List<TaskListDto>>>($"api/Task/{projectId}/Tasks");
                if(res is null) { return null; }
                if (res.StatusCode != 200) { return null; }
                return res.Content;
            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }

        }

        public async Task<bool> AddTaskToProject(int projectId, TaskCreateDto createDto )
        {
            try
            {
                var res = await _httpClient
                    .PostAsJsonAsync($"api/Task/{projectId}/Task", createDto);
                if(!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch (Exception ex) {
                _logger.LogError("Loi "+ex.Message.ToString());
                return false;
            }
        }
        public async Task<bool> RemoveTaskToProject(int projectId,int taskId)
        {
            try
            {
                var res = await _httpClient
                    .DeleteAsync($"api/Task/{projectId}/Tasks/{taskId}");
                if (!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }
        }

        public async Task<bool> UpdateTaskToProject(int taskId, TaskUpdateDto updateDto)
        {
            try
            {
                var res = await _httpClient
                    .PutAsJsonAsync($"api/Task/{taskId}", updateDto);
                if (!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }
        }

    }
}
