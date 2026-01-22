using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ProjectManage.Domain.Entities;

public partial class Task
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

    [JsonIgnore]
    public virtual User? CreatedByNavigation { get; set; }
    [JsonIgnore]
    public virtual Project? Project { get; set; }
}
