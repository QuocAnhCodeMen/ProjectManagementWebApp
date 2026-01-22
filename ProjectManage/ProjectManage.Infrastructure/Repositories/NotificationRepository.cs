using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectManage.Application.Services;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ProjectDbContext _projectDb;
        private readonly ILogger<NotificationRepository> _logger;
        public NotificationRepository(ProjectDbContext projectDb, ILogger<NotificationRepository> logger)
        {
            _projectDb = projectDb;
            _logger = logger;
        }

        public async Task<bool> AllNotifyIsRead(int userId)
        {
            try
            {
                var notificationsInUser = await _projectDb.Notifications
                                .Where(notify => notify.UserId == userId)
                                .ToListAsync();
                foreach (var notify in notificationsInUser)
                {
                    notify.IsRead = true;
                }
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }

        }

        public async Task<bool> CreateNotifyAsync(Notification notification)
        {
            try
            {
                var user = await _projectDb.Users.FindAsync(notification.UserId);
                if (user is null)
                {
                    _logger.LogError("User{Id} not Exist", notification.UserId);
                    return false;
                }
                _projectDb.Notifications.Add(notification);
                _logger.LogInformation("Add Notify");
            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }
            
            return true;
        }

        public async Task<List<Notification>?> GetAllNotificationsFromUser(int userId)
        {
            try
            {
                var notificationInUser = await _projectDb.Notifications
                                .Where(notify => notify.UserId == userId && notify.IsRead == false)
                                .OrderByDescending(notfiy => notfiy.CreatedAt)
                                .ToListAsync();
                return notificationInUser;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }

        }

        public async Task<int> GetUnreadCountFromUserAsync(int userId)
        {
            try
            {
                var unreadCount = await _projectDb.Notifications
                       .Where(notify => notify.UserId == userId && notify.IsRead == false)
                       .CountAsync();
                return (int)unreadCount;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return 0;
            }
   
        }

        public async Task<int> SaveChangesAsync()
        {
            try
            {
                var res =  await _projectDb.SaveChangesAsync();
                _logger.LogInformation("Update Database Success!");
                return res;
            }
            catch(Exception ex)
            {
                _logger.LogError("Update Database Fail!!!");
                _logger.LogError("Loi " + ex.Message.ToString());
                return -1;
            }
        }

        public async Task<bool> UpddateSetReadAsync(int notifyId)
        {
            try
            {
                var notify = await _projectDb.Notifications.FindAsync(notifyId);
                if (notify is null)
                {
                    _logger.LogError("NotifyId{Id} not Exist", notifyId);
                    return false;
                }
                notify.IsRead = true;
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }

        }

        public async Task<bool> NotifyAllUserAsync(string type, string content)
        {
            try
            {
                var users = await _projectDb.Users.ToListAsync();
                var notifications = from ur in users
                                    select new Notification
                                    {
                                        UserId = ur.Id,
                                        Type = type,
                                        Content = content,
                                        CreatedAt = DateTime.Now,
                                        IsRead = false
                                    };
                await _projectDb.Notifications.AddRangeAsync(notifications);
                return true;
            }
            catch (Exception ex) {
                _logger.LogError("loi " + ex.Message.ToString());
                return false;
            
            }

        }
    }
}
