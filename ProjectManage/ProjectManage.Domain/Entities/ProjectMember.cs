using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ProjectManage.Domain.Entities;

public partial class ProjectMember
{
    public int ProjectId { get; set; }

    public int UserId { get; set; }

    public string? RoleInProject { get; set; }

    public DateTime? JoinedAt { get; set; }
    [JsonIgnore]
    public virtual Project Project { get; set; } = null!;
    [JsonIgnore]
    public virtual User User { get; set; } = null!;
}
