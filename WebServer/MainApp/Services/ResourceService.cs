using WebServer.MainApp.Base;
using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Services
{
    public class ResourceService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ResourceService> _logger;
        public ResourceService(IHttpClientFactory httpClientFactory, 
            ILogger<ResourceService> logger)
        {
            _httpClient = httpClientFactory
                .CreateClient("ProjectManage");
            _logger = logger;
        }
        public async Task<string> UploadAsync(MultipartFormDataContent content)
        {
            try
            {
                var res = await _httpClient.PostAsync("api/Resource/Upload", content);
                var response = await res.Content.ReadFromJsonAsync<ResponseEntity<string>>();
                if (response?.StatusCode != 200)
                {
                    return "fail";
                }
                return "Success";
            }
            catch (Exception ex)
            {
                _logger.LogError("loi " + ex.Message.ToString());
                return "fail";

            }
        }

        public async Task<List<ResourceDetailDto>?> GetResourcesInProjectAsync(int projectId)
        {
            try
            {
                var res = await _httpClient
                        .GetFromJsonAsync<ResponseEntity<List<ResourceDetailDto>>>($"api/Resource/{projectId}");
                if (res?.StatusCode != 200)
                {
                    return null;
                }
                return res.Content;
            }
            catch (Exception ex) {
                _logger.LogError("loi " + ex.Message.ToString());
                return null;
            }
        }

        public async Task<List<ResourceDetailDto>?> GetAllResouceAsync()
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<List<ResourceDetailDto>>>("api/Resource/All");
                if(res is null) { return null; }
                if(res.StatusCode != 200) { return null; }
                return res.Content;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }
        }

    }
}
