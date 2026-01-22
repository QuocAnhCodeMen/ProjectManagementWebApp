using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManage.Api.Base;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;

namespace ProjectManage.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var rolesDto = await _roleService.GetAllRole();
            return rolesDto is null
                ? ResponseEntity<string>.Fail("Get Role Data fail!!!")
                : ResponseEntity<List<RoleDto>>.Ok(rolesDto, "Get Role Data Success!!");
        }
        [HttpGet("users/{UserId}")]
        public async Task<IActionResult> GetAllRoleFromUser(int UserId)
        {
            var rolesDto = await _roleService.GetAllRoleFromUser(UserId);
            return rolesDto is null
                ? ResponseEntity<string>.Fail("GetAllRoleFromUser fail!!!")
                : ResponseEntity<List<RoleDto>>.Ok(rolesDto, "GetAllRoleFromUser Success!!");

        }
        [HttpPost("users/{UserId}/Roles/{RoleId}")]
        public async Task<IActionResult> AddRoleToUser(int UserId, int RoleId)
        {
            var res = await _roleService.AddRoleForUserAsync(UserId, RoleId);
            return res
                ? ResponseEntity<string>.Ok("AddRoleToUser Success!!")
                : ResponseEntity<string>.Fail("AddRoleToUser Fail!!");

        }
        [HttpDelete("users/{UserId}/Roles/{RoleId}")]
        public async Task<IActionResult> RemoveRoleFromUser(int UserId, int RoleId) { 
            var res = await _roleService.RemoveRoleFromUserAsync(UserId, RoleId);
            return res
                ? ResponseEntity<string>.Ok("RemoveRoleFromUser Success!!")
                : ResponseEntity<string>.Fail("RemoveRoleFromUser Fail!!");


        }
    }
}
