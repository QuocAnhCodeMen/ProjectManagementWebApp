namespace WebServer.MainApp.DTOs
{
    public class NotifyViewModel
    {
        public string? Type { get; set; }
        public string? Content { get; set; }
    }
    public class NotificationListDto
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public string? Type { get; set; }

        public string? Content { get; set; }

        public bool? IsRead { get; set; }
    }

}
