using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Domain.Interfaces
{
    public interface IResourceRepository
    {
       Task<bool> UploadAsync(Resource resource, Stream fileStream);
       Task<bool> DownloadAsync(Resource resource, Stream fileStream);
        Task<Resource?> GetResouceDetailAsync(int resouceID);
        Task<List<Resource>?> GetResourceInProjectAsync(int projectId);
        Task<bool> DeleteResouceAsync(int resouceId);
        Task<List<Resource>> GetAllResoucesAsync();
        Task<List<Resource>?> GetAllResouceInProjectAsync(int projectId);

    }
}
