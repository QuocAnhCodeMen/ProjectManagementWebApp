using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface IRoleService
    {
        Task<List<RoleDto>?> GetAllRole();
        Task<List<RoleDto>?> GetAllRoleFromUser(int userId);
        Task<bool> AddRoleForUserAsync(int userId, int roleId);
        Task<bool> RemoveRoleFromUserAsync(int userId, int roleId);
    }
}
