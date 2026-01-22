
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using System.Security.Claims;
using WebServer.MainApp.Base;
using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly ILogger<AuthService> _logger;
        public AuthService(IHttpClientFactory httpClientFactoy, 
            IHttpContextAccessor httpContextAccessor,
            AuthenticationStateProvider authenticationStateProvider,
            ILogger<AuthService> logger
            )
        {
            _httpClient = httpClientFactoy.CreateClient("ProjectManage");
            _httpContextAccessor = httpContextAccessor;
            _authenticationStateProvider = authenticationStateProvider;
            _logger = logger;
        }


        public async Task<bool> SignInAsync(UserLoginDto loginDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Auth/login", loginDto);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ResponseEntity<UserLoginResultDto>>();
                    if(result is null) { return false; }
                    var content = result.Content;
                    if(content is null) { return false; }
                    //Console.WriteLine("ID: " + content.Id);
                    //Console.WriteLine("UserName: " + content.UserName);
                    if(content.Id is null || content.UserName is null||content.Token is null) { return false; }
                    var claims = new List<Claim>
                    {
                        new (ClaimTypes.Sid,content.Id.ToString()??""),
                        new (ClaimTypes.Name,content.UserName),
                        new Claim("access_token",content.Token)
                    };
                    foreach (var role in content.Roles?? new List<RoleDto>())
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role.Name));
                    }
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);
                    var context = _httpContextAccessor.HttpContext;
                    if (context is null) { return false; }
                    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                    return true;

                }
                return false;
       
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;

            }
        }
        public async Task<bool> SignOutAsync()
        {
            try
            {
                var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
                var user = authState.User;
                var idClaim = user.FindFirst(ClaimTypes.Sid);
                var UserId = idClaim is not null ? int.Parse(idClaim.Value) : 0;
                Console.WriteLine("Logout Id " + UserId);
                var response = await _httpClient.PostAsync($"api/Auth/logout/{UserId}",content:null);
                await _httpContextAccessor.HttpContext
               !.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                Console.WriteLine("Logout");
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi "+ex.Message.ToString());
                return false;
            }
           
        }
    }
}
