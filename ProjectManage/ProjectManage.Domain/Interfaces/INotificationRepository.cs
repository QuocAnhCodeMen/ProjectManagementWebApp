using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Domain.Interfaces
{
    public interface INotificationRepository
    {
        Task<bool> CreateNotifyAsync(Notification notification);
        Task<int> GetUnreadCountFromUserAsync(int userId);
        Task<List<Notification>?> GetAllNotificationsFromUser(int userId);
        Task<bool> UpddateSetReadAsync(int notifyId);
        Task<bool> AllNotifyIsRead(int userId);
        Task<int> SaveChangesAsync();
        Task<bool> NotifyAllUserAsync(string type, string content);
    }
}
