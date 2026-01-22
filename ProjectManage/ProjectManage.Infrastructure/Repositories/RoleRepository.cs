using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ProjectDbContext _projectDb;
        private readonly ILogger<RoleRepository> _logger;
        public RoleRepository(ProjectDbContext projectDb, 
            ILogger<RoleRepository> logger)
        {
            _projectDb = projectDb;
            _logger = logger;
                
        }

        public async Task<List<Role>?> GetRolesAsync()
        {
            try
            {
                var roles = await _projectDb.Roles.ToListAsync();
                return roles;
            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }
        }

        public async Task<List<Role>?> GetAllRoleFromUser(int userId)
        {
            try
            {
                var user = await _projectDb.Users
                   .Include(ur => ur.Roles)
                   .FirstOrDefaultAsync(ur=>ur.Id==userId);
                if(user is null)
                {
                    _logger.LogError("User{0} not Exist", userId);
                    return null;
                }
                return user.Roles.ToList();

            }
            catch (Exception ex)
            {
                _logger.LogError("loi " + ex.Message.ToString());
                return null;

            }
        }
        public async Task<bool> AddRoleForUserAsync(int userId, int  roleId)
        {

            try
            {
                if(roleId is 1)
                {
                    _logger.LogError("Admin Role cant not Add");
                    return false;
                }
                var user = await _projectDb.Users
                            .Include(u => u.Roles)
                            .FirstOrDefaultAsync(u => u.Id == userId);

                if (user is null)
                {
                    _logger.LogError("User{0} not Exist", userId);
                    return false;
                }
                var role = await _projectDb.Roles.FindAsync(roleId);
                if (role is null)
                {
                    _logger.LogError("Role {0} not Exist", roleId);
                    return false;
                }
                var roleInUser = user.Roles.FirstOrDefault(role => role.Id == roleId);
                if (roleInUser is not null) {
                    _logger.LogError("User{0} alreayd have Role{1}", userId, roleId);
                    return false;
                }
                user.Roles.Add(role);
                _logger.LogInformation("Add Role {0} for User {1}", roleId, userId);
                
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi: "+ex.Message.ToString());
                return false;
            }

                         
        }
        public async Task<bool> RemoveRoleFromUserAsync(int userId, int roleId)
        {
            try
            {
                if(roleId is 1)
                {
                    _logger.LogError("Admin Role can not Remove");
                    return false;
                }
                var user = await _projectDb.Users
                    .Include(u => u.Roles)
                    .FirstAsync(ur=>ur.Id==userId);
                if(user is null)
                {
                    _logger.LogError("User {0} not Exist", userId);
                    return false;
                }
                var role = user.Roles.FirstOrDefault(role=>role.Id==roleId);
                if (role is null) {
                    _logger.LogError("User{0} doesn't have Role {1}",userId, roleId);
                    return false;
                }
                user.Roles.Remove(role);
                _logger.LogInformation("Remove Role{0} from User{1}",roleId, userId);
                
                
                return true;


            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }
        }
        public async Task<int> SaveChangesAsync()
        {
            try
            {
                return await _projectDb.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("Loi: " + ex.Message.ToString());
                return -1;
            }
        }
    }
}
