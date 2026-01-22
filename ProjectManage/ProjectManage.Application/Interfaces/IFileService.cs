using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface IFileService
    {
        Task<bool> UpLoadToProjectAsync(int projectId, string FileNamee, Stream fileStream);
        Task<Stream?> DownLoadAsync(string filePath,string fileName);
        public string GetFilePath();
    }
}
