using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface INotificationService
    {
        Task<bool> CreateNotifyAsync(NotificationCreateDto createDto);
        Task<int> GetUnreadCountFromUserAsync(int userId);
        Task<List<NotificationListDto>?> GetAllNotificationsFromUser(int userId);
        Task<bool> UpddateSetReadAsync(int notifyId);
        Task<bool> AllNotifyIsRead(int userId);
        Task<bool> NotifyAllUserAsync(string type, string content);
    }
}
