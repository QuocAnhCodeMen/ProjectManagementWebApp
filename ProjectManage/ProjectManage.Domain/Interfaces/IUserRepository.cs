using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>?> GetAllUsersAsync();
        Task<User?> GetUserByNameNEmailAsync(string userName,string email);
        Task<User?> GetUserByNameAsync(string userName);
        Task<bool> CreateUserAsync(User user);
        Task<bool> UpdateUserAsync(int userId, User userUpdate);
        Task<bool> DeleteUserAsync(int userId);
        Task<bool> LogoutAsync(int userId);
        Task<User?> GetUserByIdAsync(int userId);
        Task<List<User>?> GetLeadersAsync();
        Task<int> SaveChangesAsync();
    }
}
