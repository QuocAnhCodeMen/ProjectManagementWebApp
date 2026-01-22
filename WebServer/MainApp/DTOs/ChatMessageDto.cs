namespace WebServer.MainApp.DTOs
{
    public class ChatMessageDto
    {
        public int? RoomId { get; set; }

        public int? SenderId { get; set; }

        public string? Message { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
    public class ChatMessageViewModel
    {
        public string Content { get; set; } = string.Empty;
        public string Css { get; set; } = string.Empty;
        public string? senderName { get; set; }
    }
}
