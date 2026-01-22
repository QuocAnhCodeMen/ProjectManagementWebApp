using ProjectManage.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    
    public interface IResourceService
    {
        Task<bool> UploadAsync(ResourceUploadDto resourceDto);
        Task<List<ResourceDetailDto>?> GetResourceInProjectAsync(int  projectId);
        Task<ResourceDownLoadDto?> GetResourceDownLoadAsync(int resouceId);
        Task<List<ResourceDetailDto>> GetAllResouceAsync();
        Task<List<ResourceDetailDto>?> GetAllResouceInProject(int projectId);

    }
}
