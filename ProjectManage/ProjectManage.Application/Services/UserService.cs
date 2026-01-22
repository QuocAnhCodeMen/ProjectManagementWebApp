using AutoMapper;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Logging;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ProjectManage.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHelper _passwordHelper;
        private readonly ILogger<UserService> _logger;
        private readonly IJwtAuthService _jwtAuthService;
        public UserService(IUserRepository userRepository,
            IMapper mapper,
            IPasswordHelper passwordHelper,
            ILogger<UserService> logger,
            IJwtAuthService jwtAuthService
            )
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordHelper = passwordHelper;
            _logger = logger;
            _jwtAuthService = jwtAuthService;
                
               
        }

        public async Task<UserLoginResultDto?> CheckAuthLogin(UserLoginDto userLogin)
        {

            if (userLogin.UserName is null ) { return null; } 
            var user = await _userRepository.GetUserByNameAsync(userLogin.UserName);
            if (user is null) { _logger.LogError("UserName null"); return null; }
            if(user.PasswordHash is null) { _logger.LogError("Password null"); return null; }
            var password = userLogin.Password;
            if (string.IsNullOrEmpty(password)){ return null; }
            string? passwordHash = Encoding.UTF8.GetString(user.PasswordHash);
            if (string.IsNullOrEmpty(passwordHash)){ return null; }
            var checkPassword = _passwordHelper.VerifyPassword(password, passwordHash);
            if (!checkPassword)
            {
                _logger.LogError("Password Wrong!!!");
                return null;
            }

            user.IsActive = true;
            await _userRepository.SaveChangesAsync();
            var userLoginResultDto = _mapper.Map<UserLoginResultDto>(user);
            userLoginResultDto.Token = _jwtAuthService.GenerateToken(user);
            return userLoginResultDto;
            
            
        }

        public async Task<bool> CreateUserAysnc(UserCreateDto userCreate)
        {
            var user = _mapper.Map<User>(userCreate);
            var resCreate = await _userRepository.CreateUserAsync(user);
            if (!resCreate) { return false; }
            var resUpdateDatabase = await _userRepository.SaveChangesAsync();
            if(resUpdateDatabase is -1) { return false; }
            return true;
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
           var resDelete = await _userRepository.DeleteUserAsync(userId);
            if(!resDelete) { return false; }
            var resUpdateDatabase = await _userRepository.SaveChangesAsync();
            if(resUpdateDatabase is -1) {return false; }
            return true;
        }

        public async Task<List<UserListDto>?> GetAllUser()
        {
            var users =  await _userRepository.GetAllUsersAsync();
            if (users is null) return null; 
            var usersDto = _mapper.Map<List<UserListDto>>(users);
            return usersDto;
        }

        public async Task<List<UserListDto>?> GetLeadersAsync()
        {
            var leaders = await _userRepository.GetLeadersAsync();
            if (leaders is null) { return null; }
            var leadersDto = _mapper.Map<List<UserListDto>>(leaders);
            return leadersDto;
        }

        public async Task<UserAccountDto?> GetUserAccountAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user is null) { return null; }
            var userAccountDto = _mapper.Map<UserAccountDto>(user);
            return userAccountDto;
        }

        public async Task<UserDetailDto?> GetUserDetailAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if(user is null) { return null; }
            var userDetailDto = _mapper.Map<UserDetailDto>(user);
            return userDetailDto;
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            return await _userRepository.LogoutAsync(userId);
        }
        public async Task<bool> UpdateUserAysnc(int userId, UserUpdateDto userUpdate)
        {
            var user = _mapper.Map<User>(userUpdate);
            if(userUpdate.UpdatePassword is null) { return false; }
            if (!string.IsNullOrEmpty(userUpdate.UpdatePassword))
            {
                var passwordHash = _passwordHelper.HashPassword(userUpdate.UpdatePassword);
                user.PasswordHash = Encoding.UTF8.GetBytes(passwordHash);
            }
        

            var resUpdate = await _userRepository.UpdateUserAsync(userId, user);
            if (resUpdate is false) { return false; }
            var resUpdateDatbase = await _userRepository.SaveChangesAsync();
            if(resUpdateDatbase == -1) {  return false; }
            return true;
        }
    }
}
