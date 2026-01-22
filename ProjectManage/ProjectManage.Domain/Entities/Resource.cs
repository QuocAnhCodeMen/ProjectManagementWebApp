using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ProjectManage.Domain.Entities;

public partial class Resource
{
    public int Id { get; set; }

    public int? ProjectId { get; set; }

    public int? UploadedBy { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public string? FileType { get; set; }

    public long? FileSize { get; set; }

    public DateTime? CreatedAt { get; set; }


    public virtual Project? Project { get; set; }

    public virtual ICollection<ResourcePermission> ResourcePermissions { get; set; } = new List<ResourcePermission>();
  
    public virtual User? UploadedByNavigation { get; set; }
}
