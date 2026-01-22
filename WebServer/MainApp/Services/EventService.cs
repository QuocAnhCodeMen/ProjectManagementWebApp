using WebServer.MainApp.Base;
using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Services
{
    public class EventService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<EventService> _logger;
        public EventService(IHttpClientFactory clientFactory, ILogger<EventService> logger)
        {
            _httpClient = clientFactory.CreateClient("ProjectManage");
            _logger = logger;
        }
        public async Task<List<EventListDto>?> GetAllEventAsync()
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<List<EventListDto>>>("api/Event/AllEvents");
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

        public async Task<EventDetailDto?> GetEventDetailAsync(int eventId)
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<EventDetailDto>>($"api/Event/{eventId}");
                if (res is null) { return null; }
                if (res.StatusCode != 200) {return null;}
                return res.Content;

            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            
            }
        }

        public async Task<bool> CreateEventAsync(EventCreateDto createDto)
        {
            try
            {
                var res = await _httpClient
                .PostAsJsonAsync("api/Event", createDto);
                if (!res.IsSuccessStatusCode)
                {
                    return false;
                }
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi "+ex.Message.ToString());
                return false;
            }
            
        }
        public async Task<bool> CreateEventAndNotifyAllUsersAsync(EventCreateDto createDto, string type, string content)
        {
            try
            {
                var res = await _httpClient
                .PostAsJsonAsync($"api/Event/NotifyAllUser?type={type}&content={content}", createDto);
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

        public async Task<bool> UpdateEventAsync(int eventId, EventUpdateDto updateDto)
        {
            try
            {
                var res = await _httpClient
                    .PutAsJsonAsync($"api/Event/{eventId}", updateDto);
                if (!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }

        }

        public async Task<bool> DeleteEventAsync(int eventId)
        {
            try
            {
                var res = await _httpClient
                    .DeleteAsync($"api/Event/{eventId}");
                if (!res.IsSuccessStatusCode) { return false; }
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }

        }
  
    }
}
