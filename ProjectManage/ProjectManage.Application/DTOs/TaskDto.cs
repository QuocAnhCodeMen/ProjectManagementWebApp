using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.DTOs
{
    public class TaskDetailDto
    {
        public int Id { get; set; }

        public int? ProjectId { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? Status { get; set; }

        public string? Priority { get; set; }

        public DateOnly? StartDate { get; set; }

        public DateOnly? DueDate { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }
    }

    public class TaskListDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Status { get; set; }

        public string? Priority { get; set; }
        public DateOnly? DueDate { get; set; }
    }
    public class TaskCreateDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public string Priority { get; set; } = "Normal";
        public string? Status { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? DueDate { get; set; }
        public DateTime? CreatedAt { get; set; }


    }
    public class TaskUpdateDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }

        public string? Status { get; set; }
        public string? Priority { get; set; }

        public DateOnly? StartDate { get; set; }
        public DateOnly? DueDate { get; set; }
        public DateTime? CreatedAt { get; set; }


    }


}
