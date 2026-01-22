using WebServer.MainApp.Base;
using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Services
{
    public class ChatMessageService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ChatMessageService> _logger;
        public ChatMessageService(IHttpClientFactory httpClientFactory, ILogger<ChatMessageService> logger)
        {
            _httpClient = httpClientFactory.CreateClient("ProjectManage");
            _logger = logger;
        }

        public async Task<List<ChatMessageDto>?> GetChatMessages(int roomId) {
            try
            {
                var res = await _httpClient
                        .GetFromJsonAsync<ResponseEntity<List<ChatMessageDto>>>($"api/ChatMessage/{roomId}");

                if (res?.StatusCode != 200)
                {
                    return null;
                }
                return res.Content;
            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }
        }
    }
}
