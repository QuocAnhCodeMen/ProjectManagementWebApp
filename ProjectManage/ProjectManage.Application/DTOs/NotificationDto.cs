using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.DTOs
{
    public class NotificationCreateDto
    {
        public int? UserId { get; set; }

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
