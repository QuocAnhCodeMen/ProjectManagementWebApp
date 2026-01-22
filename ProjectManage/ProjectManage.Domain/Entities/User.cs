using System;
using System.Collections.Generic;

namespace ProjectManage.Domain.Entities;

public partial class User
{
    #region old Fields
    //public int Id { get; set; }

    //public string UserName { get; set; } = null!;

    //public string? FullName { get; set; }

    //public string? Position { get; set; }

    //public string? Status { get; set; }

    //public DateTime? CreatedAt { get; set; }

    //public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

    //public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    //public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    //public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();

    //public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    //public virtual ICollection<ResourcePermission> ResourcePermissions { get; set; } = new List<ResourcePermission>();

    //public virtual ICollection<Resource> Resources { get; set; } = new List<Resource>();

    //public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();

    //public virtual ICollection<Event> EventsNavigation { get; set; } = new List<Event>();

    //public virtual ICollection<Role> Roles { get; set; } = new List<Role>();

    #endregion

    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string? FullName { get; set; }

    public string? Position { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? Email { get; set; }

    public byte[]? PasswordHash { get; set; }

    public byte[]? PasswordSalt { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<ResourcePermission> ResourcePermissions { get; set; } = new List<ResourcePermission>();

    public virtual ICollection<Resource> Resources { get; set; } = new List<Resource>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();

    public virtual ICollection<Event> EventsNavigation { get; set; } = new List<Event>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
