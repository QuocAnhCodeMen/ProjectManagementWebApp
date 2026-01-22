using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.DTOs
{
    public class ProjectListDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        
        public string? Status { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
      
        
        public string? LeaderName { get; set; }

        public int MemberCount { get; set; }
        public int TaskCount { get; set; }
        public int EventCount { get; set; }

    }

    public class ProjectUpdateDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }

        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }

        public int? LeaderId { get; set; }
    }
    public class ProjectCreateDto
    {
        // Basic info
        public string Name { get; set; } = null!; 
        public string? Description { get; set; }

        // Status
        public string Status { get; set; } = "Planning";

        // Timeline
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }

        // Leader
        public int? LeaderId { get; set; }
    }
    public class ProjectDetailDto
    {
        // ===== Basic Info =====
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Status { get; set; } = null!;

        // ===== Timeline =====
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public DateTime CreatedAt { get; set; }

        // ===== Leader =====
        public UserSummaryDto? Leader { get; set; }

        // ===== Members =====
        public List<ProjectMemberDto> Members { get; set; } = new();

        // ===== Summary =====
        public int TaskCount { get; set; }
        public int EventCount { get; set; }
        public int ResourceCount { get; set; }

        // ===== Chat =====
        public int? ChatRoomId { get; set; }
    }
    public class ProjectSmallDetailDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? LeaderName { get; set; }
        public DateOnly? EndDate { get; set; }
    }
    public class UserSummaryDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string? Status { get; set; }

    }


}
