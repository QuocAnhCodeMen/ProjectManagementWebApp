using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features.Authentication;
using ProjectManage.Application.Authorization.Requirements;
using ProjectManage.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ProjectManage.Application.Authorization.Handlers
{
    public class UserIdentityHandler : 
        AuthorizationHandler<UserIdentityRequirement, string>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, UserIdentityRequirement requirement, string userId)
        {
            var userClaimId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userClaimId == userId) {
                context.Succeed(requirement);
            }
            return Task.CompletedTask;
        }
       
    }
}
