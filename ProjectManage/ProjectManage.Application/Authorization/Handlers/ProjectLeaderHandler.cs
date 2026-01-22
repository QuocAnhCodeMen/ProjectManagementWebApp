using Microsoft.AspNetCore.Authorization;
using ProjectManage.Application.Authorization.Requirements;
using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ProjectManage.Application.Authorization.Handlers
{
    public class ProjectLeaderHandler 
        : AuthorizationHandler<ProjectLeaderRequirement, ProjectDetailDto>
    {
        protected override System.Threading.Tasks.Task HandleRequirementAsync(AuthorizationHandlerContext context, ProjectLeaderRequirement requirement, ProjectDetailDto resource)
        {
            var userId =  context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if(userId is not null && resource.Leader?.Id.ToString() == userId)
            {
                context.Succeed(requirement);
            }
            return System.Threading.Tasks.Task.CompletedTask;
        }
    }
}
