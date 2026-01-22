using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManage.Api.Base;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using System.Security.Claims;

namespace ProjectManage.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IUserRepository _userRepository;
        private readonly IJwtAuthService _jwtAuthService;
        public AuthController(IUserService userService,IUserRepository userRepository, IJwtAuthService jwtAuthService)
        {
            _userService = userService;
            _userRepository = userRepository;
            _jwtAuthService = jwtAuthService;


        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto loginDto)
        {
            // kiem tra User co ton tai khong
            // kie tra password so voi PasswordHash
            // isActive = true;
            // Password: QuocAnh@98
            if (!ModelState.IsValid)
            {
                return ResponseEntity<string>.Fail("Model is not Validate");
            }
            var res = await _userService.CheckAuthLogin(loginDto);
            
            return res is not null
                ? ResponseEntity<UserLoginResultDto>.Ok(res,"UserLogin is Correct!!")
                : ResponseEntity<string>.Fail("UserLogin is not Correct!!");
           
        }
        [HttpPost("logout/{UserId}")]
        public async Task<IActionResult> Logout(int UserId)
        {
            var res = await _userService.LogoutAsync(UserId);
            return res
                ? ResponseEntity<string>.Ok("Logout User Success")
                : ResponseEntity<string>.Fail("Logout User Fail!!");
        }
        //[HttpGet("GetToken")]
        //public async Task<IActionResult> GetToken(string name, string email)
        //{
        //    var user = await _userRepository.GetUserByNameNEmailAsync(name, email);
        //    if(user is null)
        //    {
        //        return ResponseEntity<string>.Fail("User is null");
        //    }
        //    var token = _jwtAuthService.GenerateToken(user);
        //    return token is null
        //        ? ResponseEntity<string>.Fail("Token is null")
        //        : ResponseEntity<string>.Ok(token, "Tao token thanh cong");
            

        //}
        //[HttpGet("TestAuthorise")]
        //[Authorize]
        //public async Task<IActionResult> TestAuthorise()
        //{
        //    return ResponseEntity<string>.Ok("Chi Token moi vao duoc");
        //}
    }
}
