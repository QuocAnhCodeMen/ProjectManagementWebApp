using AutoMapper;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Logging;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ProjectManage.Application.Services
{
    public class ResourceService : IResourceService
    {
        private readonly IMapper _mapper;
        private readonly IResourceRepository _resourceRepository;
        private readonly IFileService _fileService;
        private readonly ILogger<ResourceService> _logger;
        public ResourceService(IMapper mapper, 
            IResourceRepository resourceRepository,
            IFileService fileService,
            ILogger<ResourceService> logger)
        {
            _mapper = mapper;
            _resourceRepository = resourceRepository;
            _fileService = fileService;
            _logger = logger;
        }

        public async Task<List<ResourceDetailDto>> GetAllResouceAsync()
        {
            var res = await _resourceRepository.GetAllResoucesAsync();
            var resDto = _mapper.Map<List<ResourceDetailDto>>(res);
            return resDto;
        }

        public async Task<List<ResourceDetailDto>?> GetAllResouceInProject(int projectId)
        {
            var res = await _resourceRepository.GetAllResouceInProjectAsync(projectId);
            if (res is null) return null;
            var resDto = _mapper.Map<List<ResourceDetailDto>>(res);
            return resDto;
        }

        public async Task<ResourceDownLoadDto?> GetResourceDownLoadAsync(int resouceId)
        {
            try
            {
                var resouce = await _resourceRepository.GetResouceDetailAsync(resouceId);
                if (resouce is null)
                {
                    return null;
                }
                var downloadDto = new ResourceDownLoadDto();
                var provider = new FileExtensionContentTypeProvider();
                Console.WriteLine("FileName: " + resouce.FileName);
                Console.WriteLine("FilePath: " + resouce.FilePath);
                if (!provider.TryGetContentType(resouce.FileName, out var contentType))
                {
                    contentType = "application/octet-stream";
                }

                downloadDto.FileType = contentType;
                var stream  = await _fileService.DownLoadAsync(resouce!.FilePath!, resouce.FileName!);
                if (stream is null) {
                    _logger.LogError("Upload Stream is not Exsit");
                    return  null; 
                }
                downloadDto.Stream = stream;
                return downloadDto;
            }
            catch(Exception ex) {
                _logger.LogError("loi "+ex.Message.ToString());
                return null;
            }

        }

        public async Task<List<ResourceDetailDto>?> GetResourceInProjectAsync(int projectId)
        {
            var res = await _resourceRepository.GetResourceInProjectAsync(projectId);
            if (res is null) return null;
            var resDto = _mapper.Map<List<ResourceDetailDto>>(res);
            return resDto;
        }

        public async Task<bool> UploadAsync(ResourceUploadDto resourceDto)
        {
          
            
            var resouce = _mapper.Map<Resource>(resourceDto);
            resouce.FileName = Path.GetFileName(resourceDto.fileUpload.FileName);
            resouce.FileSize = resourceDto.fileUpload.Length;
            resouce.FileType = Path.GetExtension(resourceDto.fileUpload.FileName);
            resouce.CreatedAt = DateTime.Now;
            using var fileStream = resourceDto.fileUpload.OpenReadStream();
            var res = await _resourceRepository.UploadAsync(resouce, fileStream);
            return res;
           
        }
    }
}
