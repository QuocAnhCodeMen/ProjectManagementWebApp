using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;


namespace ProjectManage.Application.DTOs
{
    public class ResourceUploadDto
    {

        public int? ProjectId { get; set; }

        public int? UploadedBy { get; set; }
        public IFormFile fileUpload { get; set; } =null!;

    }
    public class ResourceDetailDto
    {
        public int Id { get; set; }
        public int? ProjectId { get; set; }

        public int? UploadedBy { get; set; }


        public string? FileName { get; set; }

        public string? FilePath { get; set; }

        public string? FileType { get; set; }

        public long? FileSize { get; set; }

        public DateTime? CreatedAt { get; set; }
    }

    public class ResourceDownLoadDto
    {
        public string? FileName { get; set; }

    
        public string? FileType { get; set; }
        public Stream? Stream { get; set; }
    }
}
