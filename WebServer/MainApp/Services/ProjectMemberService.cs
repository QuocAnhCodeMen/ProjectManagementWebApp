using WebServer.MainApp.Base;
using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Services
{
    public class ProjectMemberService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProjectMemberService> _logger;
        public ProjectMemberService(IHttpClientFactory httpClientFactory, ILogger<ProjectMemberService> logger)
        {
            _httpClient = httpClientFactory
                .CreateClient("ProjectManage");
            _logger = logger;
        }
        public async Task<List<ProjectMemberDto>?> GetProjectMembers(int projectId)
        {
            try
            {
                var response = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<List<ProjectMemberDto>>>($"api/ProjectMember/{projectId}");
                if (response?.StatusCode != 200)
                {
                    return null;
                }
                return response.Content;
            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }

        }
        public async Task<List<UserListDto>?> GetAvailableUsers(int projectId)
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<List<UserListDto>>>($"api/ProjectMember/{projectId}/available-users");
                if (res?.StatusCode != 200) { return null; }
                return res.Content;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi "+ex.Message.ToString());
                return null;
            }
        }
        public async Task<bool> AddProjectMember(int projectId,AddProjectMemberDto memberDto)
        {
            try
            {
                var res = await _httpClient
                        .PostAsJsonAsync($"api/ProjectMember/{projectId}", memberDto);
                if (!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            
            }
        }
        public async Task<bool> RemoveProjectMember(int projectId, int userId)
        {
            try
            {
                var res = await _httpClient
                    .DeleteAsync($"/api/ProjectMember/{projectId}/members/{userId}");
                if (!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }

        }

        public async Task<bool> AddMemberAndNotify(int projectId, AddProjectMemberDto memberDto)
        {
            try
            {
                var res = await _httpClient
                        .PostAsJsonAsync($"/api/ProjectMember/CrateAndNotify?projectId={projectId}", memberDto);
                if (!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;

            }

        }
        public async Task<bool> RemoveMemberAndNotify(int projectId, int userId)
        {
            try
            {
                var res = await _httpClient
                    .DeleteAsync($"api/ProjectMember/RemoveAndNotify?projectId={projectId}&userId={userId}");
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
