using System;
using System.Collections.Generic;

namespace ProjectManage.Domain.Entities;

public partial class ChatRoom
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? ProjectId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

    public virtual Project? Project { get; set; }
}
