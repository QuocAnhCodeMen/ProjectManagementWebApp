using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManage.Api.Base;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Repositories;
using System.ComponentModel.Design;

namespace ProjectManage.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceController : ControllerBase
    {
        private readonly Application.Interfaces.IResourceService _resourceService;
        
        public ResourceController(
            Application.Interfaces.IResourceService resourceService) { 
            _resourceService = resourceService;
          
        }
        [HttpPost("Upload")]
        public async Task<IActionResult> Upload([FromForm] ResourceUploadDto resourceDto)
        {
            var res = await _resourceService.UploadAsync(resourceDto);

            return res
                ? ResponseEntity<string>.Ok("Upload file Success!!")
                : ResponseEntity<string>.Fail("Upload file faild!!! ");
        }
        [HttpGet("{ProjectId}")]
        public async Task<IActionResult> GetResouresInProject(int ProjectId)
        {
            var res = await _resourceService.GetResourceInProjectAsync(ProjectId);
            
            return  res is not null
                ? ResponseEntity<List<ResourceDetailDto>>.Ok(res!, "Load Resouce Metadata Success!!!")
                : ResponseEntity<string>.Fail("Load Resouce Metadata faild!!!");
            
        }
        [HttpGet("DownLoad")]
        public async Task<IActionResult> DownLoad(int ResouceId)
        {
            var res = await _resourceService.GetResourceDownLoadAsync(ResouceId);
            if (res is null) return BadRequest();
            if (res.Stream is null) return BadRequest();
            if (res.FileType is null) return BadRequest();
          
            return File(res.Stream, res.FileType, fileDownloadName: res.FileName);
        }
        [HttpGet("All")]
        public async Task<IActionResult> GetAllResouces()
        {
            var res = await _resourceService.GetAllResouceAsync();
            return res is null
                ? ResponseEntity<string>.Fail("Load Source Meta data Faild!!!")
                : ResponseEntity<List<ResourceDetailDto>>.Ok(res, "Load Source Metadata Success!!");
        }

    }
}
