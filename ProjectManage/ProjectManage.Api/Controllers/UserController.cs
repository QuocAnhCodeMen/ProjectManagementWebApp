using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManage.Api.Base;
using ProjectManage.Application.Authorization.Requirements;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using System.Security.Claims;

namespace ProjectManage.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthorizationService _authorizationService;
        private readonly IProjectMemberService _projectMemberService;
        public UserController(IUserService userService, 
            IAuthorizationService authorizationService,
            IProjectMemberService projectMemberService)
        {
            _userService = userService;
            _authorizationService = authorizationService;
            _projectMemberService = projectMemberService;
        }
        /// <summary>
        /// lấy toàn bộ User
        /// </summary>
        /// <returns>1</returns>
       
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUser();
            return users is null
                ? ResponseEntity<string>.Fail("GetUserData faild!!!")
                : ResponseEntity<List<UserListDto>>.Ok(users, "GetAll UsersData Success!!!");
        }
        /// <summary>
        /// Lấy thông tin chi tiết của một User
        /// </summary>
        /// <param name="Id"></param>
        /// <returns>1</returns>
        [HttpGet("{Id}")]
        public async Task<IActionResult> GetUsers(int Id) {
            var res = await _userService.GetUserDetailAsync(Id);
            res?.Projects = await _projectMemberService.GetAllProjectFromUser(Id);
            return res is null
                ? ResponseEntity<string>.Fail("Get UserDetail Fail!!!")
                : ResponseEntity<UserDetailDto>.Ok(res, "Get UserDetail Success!!!");
               
        }
        /// <summary>
        /// Lấy thông tin chi tiết cho Account, có phân quyền
        /// </summary>
        /// <returns>1</returns>
        [Authorize]
        [HttpGet("me")]  
        public async Task<IActionResult> GetUserProfile()
        {
            var userClaim = HttpContext.Features.Get<UserClaimId>();
            var userId = Convert.ToInt32(userClaim?.GetId());
            var res = await _userService.GetUserAccountAsync(userId);
            res?.Projects = await _projectMemberService.GetAllProjectFromUser(userId);
            return res is null
               ? ResponseEntity<string>.Fail("Get GetUserProfile Fail!!!")
               : ResponseEntity<UserAccountDto>.Ok(res, "Get GetUserProfile Success!!!");

        }
        //[Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto userCreate)
        {
            var res = await _userService.CreateUserAysnc(userCreate);
            return res
                ? ResponseEntity<string>.Ok("Create User Success!!")
                : ResponseEntity<string>.Fail("Create User Fail!!");
        }
        //[Authorize(Roles ="Member")]
        [HttpPut("{UserId}")]
        public async Task<IActionResult> UpdateUser(int UserId, [FromBody] UserUpdateDto userUpdate) {
         
            //var authResut = await _authorizationService
            //    .AuthorizeAsync(HttpContext.User, UserId.ToString(), new UserIdentityRequirement());
            //if (!authResut.Succeeded)
            //{
            //    return Forbid();
            //}

            var res = await _userService.UpdateUserAysnc(UserId, userUpdate);
            return res
                ? ResponseEntity<string>.Ok("Update User Success!!!")
                : ResponseEntity<string>.Fail("Update User Fail!!!");
                
        }
        //[Authorize(Roles = "Admin")]
        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
           
            var res = await _userService.DeleteUserAsync(userId);
            
            return res
                ? ResponseEntity<string>.Ok($"Delete User{userId} Success")
                : ResponseEntity<string>.Fail($"Delete User {userId} falid");
        }

        [HttpGet("Leaders")]
        public async Task<IActionResult> GetLeaders()
        {
            var res = await _userService.GetLeadersAsync();
            return res is null
                ? ResponseEntity<string>.Fail("GetLeaders Fail!!!")
                : ResponseEntity<List<UserListDto>>.Ok(res, "GetLeaders Success!!!");
        }
    }
}
