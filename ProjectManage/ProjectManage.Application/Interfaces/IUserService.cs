using ProjectManage.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface IUserService
    {
        Task<List<UserListDto>?> GetAllUser();
        Task<UserLoginResultDto?> CheckAuthLogin(UserLoginDto userLogin);
        Task<bool> CreateUserAysnc(UserCreateDto userCreate);
        Task<bool> UpdateUserAysnc(int userId, UserUpdateDto userUpdate);
        Task<bool> DeleteUserAsync(int userId);
        Task<bool> LogoutAsync(int userId);
        Task<UserDetailDto?> GetUserDetailAsync(int userId);
        Task<UserAccountDto?> GetUserAccountAsync(int userId);
        Task<List<UserListDto>?> GetLeadersAsync();


    }
}
