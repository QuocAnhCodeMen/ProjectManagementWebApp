using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.DTOs
{
    public class EventCreateDto
    {
        public string? Title { get; set; }

        public string? Description { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int? CreatedBy { get; set; }

        public int? RelatedProjectId { get; set; }
    }

    public class EventUpdateDto
    {
        public string? Title { get; set; }

        public string? Description { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int? CreatedBy { get; set; }

        public int? RelatedProjectId { get; set; }
    }
    public class EventListDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }
        

    }
    public class EventDetailDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }
        public int? CreatedBy { get; set; }
        public int? RelatedProjectId { get; set; }
        public List<UserListDto> Participants { get; set; } = new List<UserListDto>();
    }
}
