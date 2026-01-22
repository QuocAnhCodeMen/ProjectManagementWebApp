using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Net.Http.Headers;

namespace WebServer.MainApp.Http.Handlers
{
    public class AuthTokenHandler:DelegatingHandler
    {
        
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AuthTokenHandler(IHttpContextAccessor httpContextAccessor)
        {
           
            _httpContextAccessor = httpContextAccessor;
        }
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context?.User?.Identity?.IsAuthenticated == true)
            {
                var token = context.User.FindFirst("access_token")?.Value;

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }
            }
            return await  base.SendAsync(request, cancellationToken);
        }
    }
}
