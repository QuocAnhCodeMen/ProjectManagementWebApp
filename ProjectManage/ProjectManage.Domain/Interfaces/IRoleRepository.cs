using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Domain.Interfaces
{
    public interface IRoleRepository
    {
        Task<List<Role>?> GetRolesAsync();
        Task<List<Role>?> GetAllRoleFromUser(int userId);
        Task<bool> AddRoleForUserAsync(int userId, int roleId);
        Task<bool> RemoveRoleFromUserAsync(int userId, int roleId);
        Task<int> SaveChangesAsync();


    }
}
