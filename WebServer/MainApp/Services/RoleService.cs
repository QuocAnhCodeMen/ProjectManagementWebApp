using WebServer.MainApp.Base;
using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Services
{
    public class RoleService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<RoleService> _logger;
        public RoleService(IHttpClientFactory clientFactory, ILogger<RoleService> logger)
        {
            _httpClient = clientFactory.CreateClient("ProjectManage");
            _logger = logger;
        }

        public async Task<List<RoleDto>?> GetAllRoleAsync()
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<List<RoleDto>>>("api/Role");
                if(res is null) { return null; }
                if (res.StatusCode != 200) { return null; }
                return res.Content;
            }
            catch (Exception ex) {
                _logger.LogError("loi " + ex.Message.ToString());
                return null;
            
            }
        }
        public async Task<List<RoleDto>?> GetAllRoleFromUserAsync(int userId)
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<List<RoleDto>>>($"api/Role/users/{userId}");
                if (res is null) { return null; }
                if (res.StatusCode != 200) { return null; }
                return res.Content;
            }
            catch (Exception ex)
            {
                _logger.LogError("loi " + ex.Message.ToString());
                return null;

            }
        }

        public async Task<bool> AddRoleToUser(int userId,int roleId)
        {
            try
            {
                var res = await _httpClient
                    .PostAsync($"api/Role/users/{userId}/Roles/{roleId}", content: null);
                if (!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi "+ex.Message.ToString());
                return false;
            }
   
        }

        public async Task<bool> RemoveRoleToUser(int userId, int roleId)
        {
            try
            {
                var res = await _httpClient
                    .DeleteAsync($"api/Role/users/{userId}/Roles/{roleId}");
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
