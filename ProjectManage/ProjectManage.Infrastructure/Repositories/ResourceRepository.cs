using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using ProjectManage.Infrastructure.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class ResourceRepository : IResourceRepository
    {
        private readonly ProjectDbContext _DbContext;
       
        IProjectRepository _projectRepository;
        ILogger<ResourceRepository> _logger; 
        IFileService _fileService;
        public ResourceRepository(ProjectDbContext dbContext, 
            IProjectRepository projectRepository,
            ILogger<ResourceRepository> logger,
            IFileService fileService)
        {
            _DbContext = dbContext;
           
            _projectRepository = projectRepository;
            _logger = logger;
            _fileService = fileService;
        }

        public Task<bool> DownloadAsync(Resource resource, Stream fileStream)
        {
            throw new NotImplementedException();
        }
        private  bool IsProjectExist(int projectId)
        {
            var resources = _DbContext.Resources;
            var isProjectExist = resources.Any(s => s.ProjectId == projectId);
            return isProjectExist;
        }
        private bool IsUploadByExist(int uploadById)
        {
            var resources = _DbContext.Resources;
            var isUploadByExist = resources.Any(s => s.UploadedBy == uploadById);
            return isUploadByExist;
        }
        public async Task<List<Resource>?> GetResourceInProjectAsync(int projectId)
        {
            try
            {
               
                if (!IsProjectExist(projectId))
                {
                    _logger.LogError("Project not Exist");
                    return null;
                }
                return await _DbContext.Resources
                                .Where(s => s.ProjectId == projectId)
                                .ToListAsync();

            }
            catch (Exception ex) {

                _logger.LogError("loi " + ex.Message.ToString());
                return null;
            }
           

        }
        public async Task<int> SaveChangesAsync()
        {
            try
            {
                var res =  await _DbContext.SaveChangesAsync();
                _logger.LogInformation("Luu Database");
                return res;
            }
            catch (Exception ex) {
                _logger.LogError("loi "+ex.Message.ToString());
                return -1;
            }
            
        }
        public async Task<bool> UploadAsync(Resource resource, Stream fileStream)
        {
            try
            {
                if (resource.ProjectId is null) { return false; }
                var existProject = await _projectRepository.GetProjectDetail((int)resource.ProjectId);
                if (existProject is null)
                {
                    _logger.LogError("ProjectId: {0} no Exist", resource.ProjectId);
                    return false;
                }
                var userUploadExist = existProject.ProjectMembers.Any(m => m.UserId == resource.UploadedBy);
                if (!userUploadExist)
                {
                    _logger.LogError("Only ProjectMember can Upload");
                    return false;
                }

                if (resource.FileName is null) {
                    _logger.LogError("Filename not Exsit");
                    return false;
                }
                var uploadResult = await _fileService.UpLoadToProjectAsync((int)resource.ProjectId, 
                    resource.FileName, fileStream);
                if (!uploadResult)
                {
                    _logger.LogError("Upload file Fail!!!");
                    return false;
                }
                resource.FilePath = _fileService.GetFilePath();
                await _DbContext.Resources.AddAsync(resource);
                await SaveChangesAsync();
                return true;
            }
            catch (Exception ex) { 
                _logger.LogError("loi: "+ex.Message.ToString());
                return false;
            }

        }

        public async Task<bool> DeleteResouceAsync(int resouceId)
        {
            
       
            var resources = _DbContext.Resources;
            var isReousceExist = resources.Any(s=>s.Id == resouceId);
            if (!isReousceExist)
            {
                _logger.LogError("Resouce {0} not Exisit", resouceId);
                return false;
            }
            var resource = await resources
                .Where(s=>s.Id  == resouceId)
                .FirstOrDefaultAsync();
            resources.Remove(resource!);
            await SaveChangesAsync();
            return true;
            
        }

        public async Task<Resource?> GetResouceDetailAsync(int resouceID)
        {
            try
            {
                var isResouceExist = _DbContext.Resources.Any(s => s.Id == resouceID);
                if (!isResouceExist)
                {
                    _logger.LogError("Resouce {0} not Exist", resouceID);
                    return null;
                }
                var resouce = await _DbContext.Resources.FindAsync(resouceID);
                Console.WriteLine("FilePathEntity: "+resouce?.FilePath);
                Console.WriteLine("FileNameEntity: " + resouce?.FileName);
                return resouce;
            }
            catch (Exception ex) {
                _logger.LogError("loi "+ex.Message.ToString());
                return null;
            }

        }

        public async Task<List<Resource>> GetAllResoucesAsync()
        {
            return await _DbContext.Resources.ToListAsync();
        }

        public async Task<List<Resource>?> GetAllResouceInProjectAsync(int projectId)
        {
            try
            {
                var resouce = _DbContext.Resources;
                if (!IsProjectExist(projectId))
                {
                    _logger.LogError("Project{0} not Exist", projectId);
                    return null;
                }
                return await resouce.Where(s => s.ProjectId == projectId).ToListAsync();

            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }
            
        }
    }
}
