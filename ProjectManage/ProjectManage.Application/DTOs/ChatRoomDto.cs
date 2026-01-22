using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.DTOs
{
    public class ChatRoomCreateDto
    {
        public string? Name { get; set; }

        public int? ProjectId { get; set; }
    }
    public class ChatRoomlistDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
    public class ChatRoomUpdateDto
    {
        public string? Name { get; set; }
        public int? ProjectId { get; set; }

        public DateTime? CreatedAt { get; set; }


    }
}

