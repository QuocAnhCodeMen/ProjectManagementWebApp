using System;
using System.Collections.Generic;

namespace ProjectManage.Domain.Entities;

public partial class ChatMessage
{
    public int Id { get; set; }

    public int? RoomId { get; set; }

    public int? SenderId { get; set; }

    public string? Message { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ChatRoom? Room { get; set; }

    public virtual User? Sender { get; set; }
}
