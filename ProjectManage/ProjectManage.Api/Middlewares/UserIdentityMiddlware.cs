using ProjectManage.Api.Base;
using System.Security.Claims;

namespace ProjectManage.Api.Middlewares
{
    public class UserIdentityMiddlware
    {
        private readonly RequestDelegate _next;
        public UserIdentityMiddlware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context) {
            var userId =  context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            UserClaimId userClaimId = new UserClaimId(userId);
            context.Features.Set(userClaimId);
        
            await _next(context);
            return;
        }
    }
}
