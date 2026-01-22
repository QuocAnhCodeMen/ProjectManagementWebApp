namespace WebServer.MainApp.DTOs
{
    public class ResourceDetailDto
    {
        public int Id { get; set; }
        public int? ProjectId { get; set; }

        public int? UploadedBy { get; set; }


        public string? FileName { get; set; }

        public string? FilePath { get; set; }

        public string? FileType { get; set; }

        //public long? FileSize { get; set; }

        //public DateTime? CreatedAt { get; set; }
    }
}
