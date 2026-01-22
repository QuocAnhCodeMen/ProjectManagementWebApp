using WebServer.MainApp.Base;
using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Services
{
    public class NotificationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<NotificationService> _logger;
        public NotificationService(IHttpClientFactory clientFactory, ILogger<NotificationService> logger)
        {
            _httpClient = clientFactory.CreateClient("ProjectManage");
            _logger = logger;
        }
        public async Task<List<NotificationListDto>?> GetAllNotificationFromUser(int userId)
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<List<NotificationListDto>>>($"api/Notification/{userId}");
                if (res is null) { return null; }
                if (res.StatusCode != 200) { return null; }
                return res.Content;
            }
            catch(Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            
            }

        }
        public async Task<bool> MarkedAllReadAsync(int userId) {
            try
            {
                var res = await _httpClient
                    .PutAsync($"api/Notification/{userId}/all-is-read",content:null);
                if (!res.IsSuccessStatusCode)
                {
                    return false; 
                }
                return true;
            }
            catch (Exception ex) { 
                _logger.LogError("Loi "+ex.Message.ToString());
                return false;
            } 
        
        }
    }
}
