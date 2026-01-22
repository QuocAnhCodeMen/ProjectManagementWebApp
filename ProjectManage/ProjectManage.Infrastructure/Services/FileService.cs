using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Infrastructure.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text;

namespace ProjectManage.Infrastructure.Services
{
    public class FileService : IFileService
    {
        IOptions<StorageOptions> _options;
        ILogger<FileService> _logger;
        private string filePath { get; set; }
        public FileService(IOptions<StorageOptions> options, 
            ILogger<FileService> logger) {
            _options = options;
            _logger = logger;
            filePath = string.Empty;
        }
        public async Task<Stream?> DownLoadAsync(string filePath, string fileName)
        {
            try
            {
                var fullPath = Path.Combine(filePath);
                if (!File.Exists(fullPath))
                {
                    _logger.LogError("Path {0} not Exist", fullPath);
                    return null;
                }
                var stream = new FileStream(
                                fullPath,
                                FileMode.Open,
                                FileAccess.Read,
                                FileShare.Read);

                return stream;
            }
            catch (Exception ex) {
                _logger.LogError("Loi "+ex.ToString());
                return null;
            }

        }

        public async Task<bool> UpLoadToProjectAsync(int projectId, 
            string FileNamee, Stream fileStream)
        {
            try
            {
                var FilePath = _options.Value.ResourceRoot + $"//Project{projectId}";
                if (!Directory.Exists(FilePath))
                {
                    Directory.CreateDirectory(FilePath);
                    _logger.LogInformation("Create Folder Project {0}", projectId);

                }
                var ext = Path.GetExtension(FileNamee);
                var FileName = $"{FileNamee}_{Guid.NewGuid()}{ext}";
                fileStream.Position = 0;
                var path = Path.Combine(FilePath, FileName);
                filePath = path;

                await using var fs = new FileStream(
                           path,
                           FileMode.Create,
                           FileAccess.Write,
                           FileShare.None
                    );
                await fileStream.CopyToAsync(fs);
                return true;
            }
            catch(Exception ex) {
                _logger.LogError("loi " + ex.Message.ToString());
                return false;
            }


        }
        public string GetFilePath()
        {
            return this.filePath;
        }
    }
}
