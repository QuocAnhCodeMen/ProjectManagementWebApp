using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.DTOs
{
    public class ProjectMemberDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string? RoleInProject { get; set; } = "Member";
        public DateTime? JoinedAt { get; set; }
    }
    public class AddProjectMemberDto
    {
        public int UserId { get; set; }
        public string? RoleInProject { get; set; } = "Member";
    }

}
