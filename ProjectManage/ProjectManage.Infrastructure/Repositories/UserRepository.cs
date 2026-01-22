using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ILogger<UserRepository> _logger;
        private readonly ProjectDbContext _projectDb;
        private readonly IPasswordHelper _passwordHelper;
        private readonly IConfiguration _configuration;
        public UserRepository(ILogger<UserRepository> logger,
            ProjectDbContext projectDb,
            IPasswordHelper passwordHelper,
            IConfiguration configuration)
        {
            _logger = logger; 
            _projectDb = projectDb;
            _passwordHelper = passwordHelper;
            _configuration = configuration;
                
        }

        public async Task<bool> CreateUserAsync(User user)
        {
            try
            {
                var userName = await _projectDb.Users
                                    .FirstOrDefaultAsync(ur=>ur.UserName == user.UserName);
                if(userName is not null)
                {
                    _logger.LogError("UserName is Unique");
                    _logger.LogError("UserName: {0} Already Exist)", user.UserName);
                    return false;
                }
                var userEmail = await _projectDb.Users
                                    .FirstOrDefaultAsync(ur => ur.Email == user.Email);
                if (userEmail is not null) {
                    _logger.LogError("userEmail is Unique");
                    _logger.LogError("userEmail: {0} Already Exist)", user.Email);
                    return false;
                }
                
                var oldPassword = _configuration.GetSection("OldPassword");
                if (oldPassword.Value is null) {
                    _logger.LogError("Check Password appseting");
                    return false;
                }
                var passwordHash =  _passwordHelper.HashPassword(oldPassword.Value);
                user.PasswordHash = Encoding.UTF8.GetBytes( passwordHash);
                
                var users =  _projectDb.Users;
                var role = await _projectDb.Roles.FindAsync(3);
                if(role is null) { return false; }
                user.Roles.Add(role);
                users.Add(user);
                _logger.LogInformation("Add User");
                return true;
            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                var user = await _projectDb.Users.FindAsync(userId);
                if (user is null)
                {
                    _logger.LogError("User {0} not Exist", userId);
                    return false;
                }
                _projectDb.Users.Remove(user);
                _logger.LogInformation("Remove User{0}", userId);
                
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi: "+ex.Message.ToString());
                return false;
            }

        }

        public async Task<List<User>?> GetAllUsersAsync()
        {
            try
            {
                return await _projectDb.Users.ToListAsync();
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi: "+ex.Message.ToString());
                return null;
            }
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            try
            {
                var user = await _projectDb.Users
                    .Include(ur => ur.Roles)
                    .Include(ur => ur.Projects)
                    .FirstOrDefaultAsync(ur => ur.Id == userId);
                if (user is null)
                {
                    _logger.LogError("User{0} Not Exist", userId);
                    return null;
                }
                return user;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }

        }

        public async Task<User?> GetUserByNameAsync(string userName)
        {
            try
            {
                var user = await _projectDb.Users
                        .Include(ur => ur.Roles)
                        .FirstOrDefaultAsync(ur => ur.UserName == userName);
                if (user is null)
                {

                    _logger.LogError("User {0} not Exist", userName);
                    return null;
                }
                return user;
            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }

        }

        public async Task<User?> GetUserByNameNEmailAsync(string userName, string email)
        {
            try
            {
                var user = await _projectDb.Users
                  .FirstOrDefaultAsync(u => u.UserName == userName && u.Email == email);
                return user;
            }
            catch(Exception ex)
            {
                _logger.LogError("loi " + ex.Message.ToString());
                return null;
            }
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            try
            {
                var user = await _projectDb.Users.FindAsync(userId);
                if (user is null)
                {
                    _logger.LogError("User{0} not Exist", userId);
                    return false;
                }
                user.IsActive = false;
                _logger.LogInformation("Update User State");
                var isSaveDatabase = await SaveChangesAsync();
                if (isSaveDatabase == -1)
                {
                    _logger.LogError("Update Database Fail!!!");
                    return false;
                }
                _logger.LogInformation("Update Database Success!!");
                return true;

            }
            catch(Exception ex)
            {
                _logger.LogError("loi: " + ex.Message.ToString());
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
                _logger.LogError("Loi: "+ex.Message.ToString());
                return -1;
            }
        }

        public async Task<bool> UpdateUserAsync(int userId, User userUpdate)
        {
            try
            {
                var users = _projectDb.Users;
                var user = await users.FindAsync(userId);
                if (user is null)
                {
                    _logger.LogError("User {} not Exist", userId);
                    return false;
                }
                user.UserName = userUpdate.UserName;
                user.Email = userUpdate.Email;
                user.FullName = userUpdate.FullName;
                if(userUpdate.PasswordHash is not null)
                {
                    string passordHast = Encoding.UTF8.GetString(userUpdate.PasswordHash);
                    if (!string.IsNullOrEmpty(passordHast))
                    {
                        user.PasswordHash = userUpdate.PasswordHash;
                    }
                }
                user.Position = userUpdate.Position;
                _logger.LogInformation("Update User{0}", userId);

                return true;
            }
            catch (Exception ex) {
                _logger.LogError("loi " + ex.Message.ToString());
                return false;
            }



        }

        public async Task<List<User>?> GetLeadersAsync()
        {
            try
            {
                var users = _projectDb.Users
                        .Include(ur => ur.Roles);
                var leaders = from u in users
                              from role in u.Roles
                              where role.Id == 2
                              select u;
                return await leaders.ToListAsync();
            }
            catch (Exception ex)
            {

                _logger.LogError("loi " + ex.Message.ToString());
                return null;
            }
        }
    }
}
