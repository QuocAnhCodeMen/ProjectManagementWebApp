using ProjectManage.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface IProjectMemberService
    {
        Task<IEnumerable<ProjectMemberDto>?> GetProjectMembersAsync(int ProjectId);
        Task<bool> AddProjectMemberAsync(int ProjectId, AddProjectMemberDto memberDto);
        Task<bool> RemoveProjectMemberAsync(int ProjectId, int UserId);
        
        Task<List<ProjectSmallDetailDto>?> GetAllProjectFromUser(int userId);
        Task<List<UserListDto>?> GetAvailableUsersAsync(int projectId);

        Task<bool> AddMemberAndNotifyAsync(int ProjectId,AddProjectMemberDto memberDto);
        Task<bool> RemoveMemberAndNotifyAsync(int projectId, int userId);
    }
}
