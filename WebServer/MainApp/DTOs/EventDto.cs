namespace WebServer.MainApp.DTOs
{
    public class EventDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public int RelatedProjectId { get; set; }
    }
    public class EventListDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }
       

    }

    public class EventCreateDto
    {
        public string? Title { get; set; }

        public string? Description { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int? CreatedBy { get; set; }

        public int? RelatedProjectId { get; set; }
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

    public class EventUpdateDto
    {
        public string? Title { get; set; }

        public string? Description { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int? CreatedBy { get; set; }

        public int? RelatedProjectId { get; set; }
    }

    public class SchedulerEventViewModel
    {
        public string Id { get; set; } = default!;
        public string Title { get; set; } = default!;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string? Description { get; set; }
        public bool AllDay { get; set; }
        public string? RecurrenceRule { get; set; }

        // map ngược lại backend
        public int BackendEventId => int.Parse(Id);
    }

}
