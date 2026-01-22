using Microsoft.AspNetCore.Mvc;
using WebServer.MainApp.Base;
using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Services
{
    public class UserService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<UserService> _logger;
        public UserService(IHttpClientFactory httpClientFactory,
            ILogger<UserService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("ProjectManage");
            _logger = logger;
        }
        public async Task<List<UserListDto>?> GetAllUsers()
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<List<UserListDto>>>("api/User");
                if (res is null) { return null; }
                if (res.StatusCode != 200) { return null; }
                return res.Content;
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }

        }
        public async Task<UserDetailDto?> GetUserDetailAysnc(int userId)
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<UserDetailDto>>($"api/User/{userId}");
                if (res is null) { return null; }
                if (res.StatusCode != 200) { return null; }
                return res.Content;
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }
        }
        public async Task<bool> CreateUserAsync(UserCreateDto userCreateDto)
        {
            try
            {
                var res = await _httpClient.PostAsJsonAsync("api/User", userCreateDto);
                if (!res.IsSuccessStatusCode)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }

        }
        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                var res = await _httpClient
                    .DeleteAsync($"api/User/{userId}");
                if (!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }

        }
        public async Task<bool> EditUserAsync(int userId, UserUpdateDto userUpdateDto)
        {
            try
            {
                var res = await _httpClient
                    .PutAsJsonAsync($"api/User/{userId}", userUpdateDto);
                if (!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }
        }

        public async Task<UserAccountDto?> GetUserAccount()
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<UserAccountDto>>("api/User/me");
                if (res is null) { return null; }
                if (res.StatusCode != 200) { return null; }
                return res.Content;
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }
        }
        public async Task<List<UserListDto>?> GetLeadersAsync()
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<List<UserListDto>>>("api/User/Leaders");
                if (res is null) { return null; }
                ;
                if (res.StatusCode != 200) { return null; }
                return res.Content;
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;

            }
        }
    }
}
