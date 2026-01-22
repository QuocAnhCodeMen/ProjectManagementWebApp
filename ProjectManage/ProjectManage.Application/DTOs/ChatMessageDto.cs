using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.DTOs
{
    public class ChatMessageDto
    {
        public int? RoomId { get; set; }

        public int? SenderId { get; set; }

        public string? Message { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
