using System;
using System.Collections.Generic;

namespace ProjectManage.Domain.Entities;

public partial class Event
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public int? CreatedBy { get; set; }

    public int? RelatedProjectId { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual Project? RelatedProject { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
