using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebServer.MainApp.Base;
using WebServer.MainApp.DTOs;
using WebServer.MainApp.Pages;

namespace WebServer.MainApp.Services
{
    public class ProjectService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProjectService> _logger;
        public ProjectService( IHttpClientFactory httpClientFactory, ILogger<ProjectService> logger)
        {
            _httpClient = httpClientFactory
                .CreateClient("ProjectManage");
            _logger = logger;
        }
        public async Task<List<ProjectListDTO>?> GetAllProductAsync()
        {
            try
            {
                var res = await _httpClient
                    .GetFromJsonAsync<ResponseEntity<List<ProjectListDTO>>>("api/Project");

                return res is null
                    ? null
                    : res.Content;
            }
            catch(Exception ex) 
            {
                _logger.LogError("loi " + ex.Message.ToString());
                return null;
            }

        }
        public async Task<ProjectDetailDto?> GetProjectDetail(int id)
        {
            try
            {
                var res = await _httpClient
                .GetFromJsonAsync<ResponseEntity<ProjectDetailDto>>($"api/Project/{id}");
                return res is null
                    ? null
                    : res.Content;
            }
            catch (Exception ex) {
                _logger.LogError("loi " + ex.Message.ToString());
                return null;
            }
        }
        public async Task<string> CreateProject(ProjectCreateDto createDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                       "api/Project",
                       createDto);
                var result = await response.Content
                        .ReadFromJsonAsync<ResponseEntity<string>>();

                if (result?.StatusCode != 200)
                {
                    return "fail";
                }

                return "Success";
            }
            catch(Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return string.Empty;
            }

        }
        public async Task<string> UpdateProject(int id, ProjectUpdateDto updateDto)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync(
                   $"api/Project/{id}",
                   updateDto);
                Console.WriteLine(updateDto.Name);
                var result = await response.Content
                        .ReadFromJsonAsync<ResponseEntity<string>>();
                if (result?.StatusCode != 200)
                {
                    return "fail";
                }

                return "Success";
            }
            catch(Exception ex)
            {
                _logger.LogError("loi "+ex.Message.ToString());
                return "fail";
            }

        }
        public async Task<string> DeleteProject(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/Project/{id}");

                var result = await response.Content
                        .ReadFromJsonAsync<ResponseEntity<string>>();
                if (result?.StatusCode != 200)
                {
                    return "fail";
                }

                return "Success";
            }
            catch (Exception ex) {
                _logger.LogError("loi " + ex.Message.ToString());
                return string.Empty;
            }

        }



    }
}
