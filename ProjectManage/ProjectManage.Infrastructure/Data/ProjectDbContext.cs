using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProjectManage.Domain.Entities;

namespace ProjectManage.Infrastructure.Data;

public partial class ProjectDbContext : DbContext
{
    #region old Filed
    //public ProjectDbContext()
    //{
    //}

    //public ProjectDbContext(DbContextOptions<ProjectDbContext> options)
    //    : base(options)
    //{
    //}

    //public virtual DbSet<ChatMessage> ChatMessages { get; set; }

    //public virtual DbSet<ChatRoom> ChatRooms { get; set; }

    //public virtual DbSet<Event> Events { get; set; }

    //public virtual DbSet<Notification> Notifications { get; set; }

    //public virtual DbSet<Project> Projects { get; set; }

    //public virtual DbSet<ProjectMember> ProjectMembers { get; set; }

    //public virtual DbSet<Resource> Resources { get; set; }

    //public virtual DbSet<ResourcePermission> ResourcePermissions { get; set; }

    //public virtual DbSet<Role> Roles { get; set; }

    //public virtual DbSet<Domain.Entities.Task> Tasks { get; set; }

    //public virtual DbSet<User> Users { get; set; }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //    => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    modelBuilder.Entity<ChatMessage>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("PK__ChatMess__3214EC0713584D44");

    //        entity.Property(e => e.CreatedAt)
    //            .HasDefaultValueSql("(getdate())")
    //            .HasColumnType("datetime");

    //        entity.HasOne(d => d.Room).WithMany(p => p.ChatMessages)
    //            .HasForeignKey(d => d.RoomId)
    //            .HasConstraintName("FK__ChatMessa__RoomI__02FC7413");

    //        entity.HasOne(d => d.Sender).WithMany(p => p.ChatMessages)
    //            .HasForeignKey(d => d.SenderId)
    //            .HasConstraintName("FK__ChatMessa__Sende__03F0984C");
    //    });

    //    modelBuilder.Entity<ChatRoom>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("PK__ChatRoom__3214EC0741525FDE");

    //        entity.Property(e => e.CreatedAt)
    //            .HasDefaultValueSql("(getdate())")
    //            .HasColumnType("datetime");
    //        entity.Property(e => e.Name).HasMaxLength(200);

    //        entity.HasOne(d => d.Project).WithMany(p => p.ChatRooms)
    //            .HasForeignKey(d => d.ProjectId)
    //            .HasConstraintName("FK__ChatRooms__Proje__7F2BE32F");
    //    });

    //    modelBuilder.Entity<Event>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("PK__Events__3214EC07A354EA0E");

    //        entity.Property(e => e.EndTime).HasColumnType("datetime");
    //        entity.Property(e => e.StartTime).HasColumnType("datetime");
    //        entity.Property(e => e.Title).HasMaxLength(200);

    //        entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Events)
    //            .HasForeignKey(d => d.CreatedBy)
    //            .HasConstraintName("FK__Events__CreatedB__76969D2E");

    //        entity.HasOne(d => d.RelatedProject).WithMany(p => p.Events)
    //            .HasForeignKey(d => d.RelatedProjectId)
    //            .HasConstraintName("FK__Events__RelatedP__778AC167");

    //        entity.HasMany(d => d.Users).WithMany(p => p.EventsNavigation)
    //            .UsingEntity<Dictionary<string, object>>(
    //                "EventParticipant",
    //                r => r.HasOne<User>().WithMany()
    //                    .HasForeignKey("UserId")
    //                    .OnDelete(DeleteBehavior.ClientSetNull)
    //                    .HasConstraintName("FK__EventPart__UserI__7B5B524B"),
    //                l => l.HasOne<Event>().WithMany()
    //                    .HasForeignKey("EventId")
    //                    .OnDelete(DeleteBehavior.ClientSetNull)
    //                    .HasConstraintName("FK__EventPart__Event__7A672E12"),
    //                j =>
    //                {
    //                    j.HasKey("EventId", "UserId").HasName("PK__EventPar__A83C44D4890288B9");
    //                    j.ToTable("EventParticipants");
    //                });
    //    });

    //    modelBuilder.Entity<Notification>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("PK__Notifica__3214EC077AFFF6B4");

    //        entity.Property(e => e.CreatedAt)
    //            .HasDefaultValueSql("(getdate())")
    //            .HasColumnType("datetime");
    //        entity.Property(e => e.IsRead).HasDefaultValue(false);
    //        entity.Property(e => e.Type).HasMaxLength(50);

    //        entity.HasOne(d => d.User).WithMany(p => p.Notifications)
    //            .HasForeignKey(d => d.UserId)
    //            .HasConstraintName("FK__Notificat__UserI__08B54D69");
    //    });

    //    modelBuilder.Entity<Project>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("PK__Projects__3214EC0720262F68");

    //        entity.Property(e => e.CreatedAt)
    //            .HasDefaultValueSql("(getdate())")
    //            .HasColumnType("datetime");
    //        entity.Property(e => e.Description).HasMaxLength(500);
    //        entity.Property(e => e.Name).HasMaxLength(200);
    //        entity.Property(e => e.Status).HasMaxLength(30);

    //        entity.HasOne(d => d.Leader).WithMany(p => p.Projects)
    //            .HasForeignKey(d => d.LeaderId)
    //            .HasConstraintName("FK__Projects__Leader__534D60F1");
    //    });

    //    modelBuilder.Entity<ProjectMember>(entity =>
    //    {
    //        entity.HasKey(e => new { e.ProjectId, e.UserId }).HasName("PK__ProjectM__A7623234F837A354");

    //        entity.Property(e => e.JoinedAt)
    //            .HasDefaultValueSql("(getdate())")
    //            .HasColumnType("datetime");
    //        entity.Property(e => e.RoleInProject).HasMaxLength(50);

    //        entity.HasOne(d => d.Project).WithMany(p => p.ProjectMembers)
    //            .HasForeignKey(d => d.ProjectId)
    //            .OnDelete(DeleteBehavior.ClientSetNull)
    //            .HasConstraintName("FK__ProjectMe__Proje__571DF1D5");

    //        entity.HasOne(d => d.User).WithMany(p => p.ProjectMembers)
    //            .HasForeignKey(d => d.UserId)
    //            .OnDelete(DeleteBehavior.ClientSetNull)
    //            .HasConstraintName("FK__ProjectMe__UserI__5812160E");
    //    });

    //    modelBuilder.Entity<Resource>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("PK__Resource__3214EC07518FBAF8");

    //        entity.Property(e => e.CreatedAt)
    //            .HasDefaultValueSql("(getdate())")
    //            .HasColumnType("datetime");
    //        entity.Property(e => e.FileName).HasMaxLength(255);
    //        entity.Property(e => e.FileType).HasMaxLength(50);

    //        entity.HasOne(d => d.Project).WithMany(p => p.Resources)
    //            .HasForeignKey(d => d.ProjectId)
    //            .HasConstraintName("FK__Resources__Proje__6EF57B66");

    //        entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.Resources)
    //            .HasForeignKey(d => d.UploadedBy)
    //            .HasConstraintName("FK__Resources__Uploa__6FE99F9F");
    //    });

    //    modelBuilder.Entity<ResourcePermission>(entity =>
    //    {
    //        entity.HasKey(e => new { e.ResourceId, e.UserId }).HasName("PK__Resource__9FA90DAB58FE3F8C");

    //        entity.HasOne(d => d.Resource).WithMany(p => p.ResourcePermissions)
    //            .HasForeignKey(d => d.ResourceId)
    //            .OnDelete(DeleteBehavior.ClientSetNull)
    //            .HasConstraintName("FK__ResourceP__Resou__72C60C4A");

    //        entity.HasOne(d => d.User).WithMany(p => p.ResourcePermissions)
    //            .HasForeignKey(d => d.UserId)
    //            .OnDelete(DeleteBehavior.ClientSetNull)
    //            .HasConstraintName("FK__ResourceP__UserI__73BA3083");
    //    });

    //    modelBuilder.Entity<Role>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("PK__Roles__3214EC074A01D14A");

    //        entity.Property(e => e.Name).HasMaxLength(50);
    //    });

    //    modelBuilder.Entity<Domain.Entities.Task>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("PK__Tasks__3214EC077A3404D6");

    //        entity.Property(e => e.CreatedAt)
    //            .HasDefaultValueSql("(getdate())")
    //            .HasColumnType("datetime");
    //        entity.Property(e => e.Description).HasMaxLength(100);
    //        entity.Property(e => e.Priority).HasMaxLength(30);
    //        entity.Property(e => e.Status).HasMaxLength(30);
    //        entity.Property(e => e.Title).HasMaxLength(50);

    //        entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Tasks)
    //            .HasForeignKey(d => d.CreatedBy)
    //            .HasConstraintName("FK__Tasks__CreatedBy__5CD6CB2B");

    //        entity.HasOne(d => d.Project).WithMany(p => p.Tasks)
    //            .HasForeignKey(d => d.ProjectId)
    //            .HasConstraintName("FK__Tasks__ProjectId__5BE2A6F2");
    //    });

    //    modelBuilder.Entity<User>(entity =>
    //    {
    //        entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07F9D759B1");

    //        entity.Property(e => e.CreatedAt)
    //            .HasDefaultValueSql("(getdate())")
    //            .HasColumnType("datetime");
    //        entity.Property(e => e.FullName).HasMaxLength(50);
    //        entity.Property(e => e.Position).HasMaxLength(100);
    //        entity.Property(e => e.Status).HasMaxLength(20);
    //        entity.Property(e => e.UserName).HasMaxLength(30);

    //        entity.HasMany(d => d.Roles).WithMany(p => p.Users)
    //            .UsingEntity<Dictionary<string, object>>(
    //                "UserRole",
    //                r => r.HasOne<Role>().WithMany()
    //                    .HasForeignKey("RoleId")
    //                    .OnDelete(DeleteBehavior.ClientSetNull)
    //                    .HasConstraintName("FK__UserRoles__RoleI__4F7CD00D"),
    //                l => l.HasOne<User>().WithMany()
    //                    .HasForeignKey("UserId")
    //                    .OnDelete(DeleteBehavior.ClientSetNull)
    //                    .HasConstraintName("FK__UserRoles__UserI__4E88ABD4"),
    //                j =>
    //                {
    //                    j.HasKey("UserId", "RoleId").HasName("PK__UserRole__AF2760AD41373E04");
    //                    j.ToTable("UserRoles");
    //                });
    //    });

    //    OnModelCreatingPartial(modelBuilder);
    //}

    //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    #endregion
    public ProjectDbContext()
    {
    }

    public ProjectDbContext(DbContextOptions<ProjectDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChatMessage> ChatMessages { get; set; }

    public virtual DbSet<ChatRoom> ChatRooms { get; set; }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectMember> ProjectMembers { get; set; }

    public virtual DbSet<Resource> Resources { get; set; }

    public virtual DbSet<ResourcePermission> ResourcePermissions { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Domain.Entities.Task> Tasks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChatMess__3214EC0713584D44");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Room).WithMany(p => p.ChatMessages)
                .HasForeignKey(d => d.RoomId)
                .HasConstraintName("FK__ChatMessa__RoomI__02FC7413");

            entity.HasOne(d => d.Sender).WithMany(p => p.ChatMessages)
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("FK__ChatMessa__Sende__03F0984C");
        });

        modelBuilder.Entity<ChatRoom>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChatRoom__3214EC0741525FDE");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(200);

            entity.HasOne(d => d.Project).WithMany(p => p.ChatRooms)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK__ChatRooms__Proje__7F2BE32F");
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Events__3214EC07A354EA0E");

            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Events)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK__Events__CreatedB__76969D2E");

            entity.HasOne(d => d.RelatedProject).WithMany(p => p.Events)
                .HasForeignKey(d => d.RelatedProjectId)
                .HasConstraintName("FK__Events__RelatedP__778AC167");

            entity.HasMany(d => d.Users).WithMany(p => p.EventsNavigation)
                .UsingEntity<Dictionary<string, object>>(
                    "EventParticipant",
                    r => r.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__EventPart__UserI__7B5B524B"),
                    l => l.HasOne<Event>().WithMany()
                        .HasForeignKey("EventId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .HasConstraintName("FK__EventPart__Event__7A672E12"),
                    j =>
                    {
                        j.HasKey("EventId", "UserId").HasName("PK__EventPar__A83C44D4890288B9");
                        j.ToTable("EventParticipants");
                    });
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Notifica__3214EC077AFFF6B4");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsRead).HasDefaultValue(false);
            entity.Property(e => e.Type).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Notificat__UserI__08B54D69");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Projects__3214EC0720262F68");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(30);

            entity.HasOne(d => d.Leader).WithMany(p => p.Projects)
                .HasForeignKey(d => d.LeaderId)
                .HasConstraintName("FK__Projects__Leader__534D60F1");
        });

        modelBuilder.Entity<ProjectMember>(entity =>
        {
            entity.HasKey(e => new { e.ProjectId, e.UserId }).HasName("PK__ProjectM__A7623234F837A354");

            entity.Property(e => e.JoinedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RoleInProject).HasMaxLength(50);

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectMembers)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProjectMe__Proje__571DF1D5");

            entity.HasOne(d => d.User).WithMany(p => p.ProjectMembers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProjectMe__UserI__5812160E");
        });

        modelBuilder.Entity<Resource>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Resource__3214EC07518FBAF8");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FileType).HasMaxLength(50);

            entity.HasOne(d => d.Project).WithMany(p => p.Resources)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK__Resources__Proje__6EF57B66");

            entity.HasOne(d => d.UploadedByNavigation).WithMany(p => p.Resources)
                .HasForeignKey(d => d.UploadedBy)
                .HasConstraintName("FK__Resources__Uploa__6FE99F9F");
        });

        modelBuilder.Entity<ResourcePermission>(entity =>
        {
            entity.HasKey(e => new { e.ResourceId, e.UserId }).HasName("PK__Resource__9FA90DAB58FE3F8C");

            entity.HasOne(d => d.Resource).WithMany(p => p.ResourcePermissions)
                .HasForeignKey(d => d.ResourceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ResourceP__Resou__72C60C4A");

            entity.HasOne(d => d.User).WithMany(p => p.ResourcePermissions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ResourceP__UserI__73BA3083");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roles__3214EC074A01D14A");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Domain.Entities.Task>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tasks__3214EC077A3404D6");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.Priority).HasMaxLength(30);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.Title).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK__Tasks__CreatedBy__5CD6CB2B");

            entity.HasOne(d => d.Project).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK__Tasks__ProjectId__5BE2A6F2");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07F9D759B1");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastLoginAt).HasColumnType("datetime");
            entity.Property(e => e.Position).HasMaxLength(100);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.UserName).HasMaxLength(30);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__UserRoles__RoleI__4F7CD00D"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__UserRoles__UserI__4E88ABD4"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId").HasName("PK__UserRole__AF2760AD41373E04");
                        j.ToTable("UserRoles");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
