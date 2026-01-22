using System;
using System.Collections.Generic;

namespace ProjectManage.Domain.Entities;

public partial class ResourcePermission
{
    public int ResourceId { get; set; }

    public int UserId { get; set; }

    public bool? CanView { get; set; }

    public bool? CanEdit { get; set; }

    public bool? CanDelete { get; set; }

    public virtual Resource Resource { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
