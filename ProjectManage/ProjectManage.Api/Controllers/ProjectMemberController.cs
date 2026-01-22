using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManage.Api.Base;
using ProjectManage.Application.Authorization.Requirements;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;

namespace ProjectManage.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectMemberController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IProjectMemberService _projectMemberService;
        private readonly IAuthorizationService _authorService;
        public ProjectMemberController(IProjectService projectService, 
            IProjectMemberService projectMemberService,
            IAuthorizationService authorService)
        {
            _projectService = projectService;
            _projectMemberService = projectMemberService;
            _authorService = authorService;
        }

        /// <summary>
        /// lấy ra danh sách toàn bộ thành viên tham gia project
        /// </summary>
        /// <param name="projectID"></param>
        /// <returns>dsd</returns>

        [HttpGet("{projectId}")]
        public async Task<IActionResult> GetProjectMembers(int projectId)
        {
            var membersDto = await _projectMemberService.GetProjectMembersAsync(projectId);
            return membersDto is null
                ? ResponseEntity<string>.Fail("Fail")
                : ResponseEntity<List<ProjectMemberDto>>.Ok(membersDto.ToList(), "Success!!!");
        }
        /// <summary>
        /// thêm thành viên mới vào Project
        /// </summary>
        /// <param name="projectID"></param>
        /// <param name="projectMemberDto"></param>
        /// <returns>d</returns>
       
        [HttpPost("{projectId}")]
        public async Task<IActionResult> AddProjectMemmer(int projectId,
            [FromBody] AddProjectMemberDto memberDto)
        {
            var project = await _projectService.GetProjectDetailById(projectId);
            if (project == null) return NotFound();
            foreach (var claim in HttpContext.User.Claims)
            {
                Console.WriteLine(claim.ToString());
            }
            var authResut = await _authorService.AuthorizeAsync(HttpContext.User, project, new ProjectLeaderRequirement());
            if (!authResut.Succeeded)
            {
                return Forbid();
            }
            var res = await _projectMemberService.AddProjectMemberAsync(projectId, memberDto);
            return res
                ? ResponseEntity<string>.Ok("Add Member Success!!")
                : ResponseEntity<string>.Fail("Add member faild!!!");
        }
        /// <summary>
        /// loại thành viên ra khỏi Project
        /// </summary>
        /// <param name="projectID"></param>
        /// <param name="userID"></param>
        /// <returns>d</returns>
        [HttpDelete("{projectId}/members/{userId}")]
        public async Task<IActionResult> RemoveProjectMember(int projectId, int userId)
        {
            var res = await _projectMemberService.RemoveProjectMemberAsync(projectId, userId);
            return res
                ? ResponseEntity<string>.Ok("Remove Member Success!!")
                : ResponseEntity<string>.Fail("Remove member faild!!!");
        }
        /// <summary>
        /// lấy ra tất cả User hiện không có trong ProjectMember
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns>2</returns>
        [HttpGet("{projectId}/available-users")]
        public async Task<IActionResult> GetAvailableUsers(int projectId)
        {
            var res = await _projectMemberService.GetAvailableUsersAsync(projectId);
            return res is not null
                ? ResponseEntity<List<UserListDto>>.Ok(res)
                : ResponseEntity<string>.Fail("Fail!!!");
        }
        [Authorize(Roles = "Leader")]
        [HttpPost("CrateAndNotify")]
        public async Task<IActionResult> AddMemberAndNotify(int projectId,
            [FromBody] AddProjectMemberDto memberDto)
        {
            var project = await _projectService.GetProjectDetailById(projectId);
            if (project == null) {return NotFound();}
            var authResut = await _authorService
                .AuthorizeAsync(HttpContext.User, project, new ProjectLeaderRequirement());
            if (!authResut.Succeeded)
            {
                return Forbid();
            }
            var res = await _projectMemberService.AddMemberAndNotifyAsync(projectId, memberDto);
            return res
                ? ResponseEntity<string>.Ok("AddMemberAndNotify Success!!")
                : ResponseEntity<string>.Fail("AddMemberAndNotify faild!!!");
        }
        [Authorize(Roles = "Leader")]
        [HttpDelete("RemoveAndNotify")]
        public async Task<IActionResult> RemoveMemberAndNotify(int projectId, int userId)
        {
            var project = await _projectService.GetProjectDetailById(projectId);
            if (project == null) { return NotFound(); }
            var authResut = await _authorService
                .AuthorizeAsync(HttpContext.User, project, new ProjectLeaderRequirement());
            if (!authResut.Succeeded)
            {
                return Forbid();
            }
            var res = await _projectMemberService.RemoveMemberAndNotifyAsync(projectId,userId);
            return res
                ? ResponseEntity<string>.Ok("RemoveMemberAndNotify Success!!")
                : ResponseEntity<string>.Fail("RemoveMemberAndNotify faild!!!");
        }

    }
}
