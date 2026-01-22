using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProjectManage.Api.Base;
using ProjectManage.Application.Authorization.Requirements;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Application.Services;
using ProjectManage.Domain.Interfaces;

namespace ProjectManage.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController: ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IAuthorizationService _authorService;
        private readonly IProjectRoomService _projectRoomService;
        public ProjectController(IProjectService projectService, 
            IAuthorizationService authorizationService,
            IProjectRoomService projectRoomService
            ) { 
            _projectService = projectService;
            _authorService = authorizationService;
           
            _projectRoomService = projectRoomService;
        
        
        }
        /// <summary>
        /// lấy toàn bộ Project
        /// </summary>
        /// <returns>12</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllProject()
        {
            var res = await _projectService.GetAllProject();
            return res is null
                ? ResponseEntity<string>.Fail("ProjectServiceFail")
                : ResponseEntity<List<ProjectListDTO>>.Ok(res, "ProjectService OK!!!");
        }
        /// <summary>
        /// trả về một Project cụ thể dựa trên ID
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns>ds</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProjectDetail(int id)
        {
            var res = await _projectService.GetProjectDetailById(id);
            return res is null
                ? ResponseEntity<string>.Fail("Lay Data cua ProjectDetail that bai")
                : ResponseEntity<ProjectDetailDto>.Ok(res, "Lay Data ProjectDetail thanh cong");

        }
        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProject([FromBody] ProjectCreateDto createDto)
        {
            var res = await _projectRoomService.CreateProjectAndRoomAsync(createDto);
            return res
                ? ResponseEntity<string>.Ok("Success!!!")
                : ResponseEntity<string>.Fail("Create Project and Room Fail!!!");
        }
        //[Authorize(Roles = "Leader")]
        [Authorize(Roles ="Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(int id, [FromBody] ProjectUpdateDto updateDto)
        {
            //var project = await _projectService.GetProjectDetailById(id);
            //if (project == null) return NotFound();
            //foreach (var claim in HttpContext.User.Claims)
            //{
            //    Console.WriteLine(claim.ToString());
            //}
            //var authResut = await _authorService.AuthorizeAsync(HttpContext.User, project, new ProjectLeaderRequirement());
            //if (!authResut.Succeeded)
            //{
            //    return Forbid();
            //}

            var res = await _projectService.UpdateAsync(id, updateDto);
            return res
               ? ResponseEntity<string>.Ok("Success!!")
               : ResponseEntity<string>.Fail("Fail");

        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var res = await _projectService.DeleteAsync(id);
            return res
               ? ResponseEntity<string>.Ok("Success!!!")
               : ResponseEntity<string>.Fail("Fail");
        }
    
    }
}
