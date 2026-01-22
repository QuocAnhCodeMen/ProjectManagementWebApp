using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IMapper _mapper;
        public NotificationService(INotificationRepository notificationRepository, IMapper mapper)
        {
            _notificationRepository = notificationRepository;
            _mapper = mapper;
        }
        public async Task<bool> AllNotifyIsRead(int userId)
        {
            var res = await _notificationRepository.AllNotifyIsRead(userId);
            if(res is false) { return false; }
            var resData = await _notificationRepository.SaveChangesAsync();
            if (resData is -1) { return false; }
            return true;
        }

        public async Task<bool> CreateNotifyAsync(NotificationCreateDto createDto)
        {
            var notifyEntity = _mapper.Map<Notification>(createDto);
            var resCreate = await _notificationRepository.CreateNotifyAsync(notifyEntity);
            if(resCreate is false) { return false; }
            var resData = await _notificationRepository.SaveChangesAsync();
            if(resData is -1) { return false; }
            return true;
        }

        public async Task<List<NotificationListDto>?> GetAllNotificationsFromUser(int userId)
        {
            var notifyListEntity = await _notificationRepository.GetAllNotificationsFromUser(userId);
            if(notifyListEntity is null) { return null; }
            var resData = await _notificationRepository.SaveChangesAsync();
            if (resData is -1) { return null; }
            var listDto = _mapper.Map<List<NotificationListDto>>(notifyListEntity);
            return listDto;
        }

        public async Task<int> GetUnreadCountFromUserAsync(int userId)
        {
            return await _notificationRepository.GetUnreadCountFromUserAsync(userId);
        }

        public async Task<bool> UpddateSetReadAsync(int notifyId)
        {
            var res = await _notificationRepository.UpddateSetReadAsync(notifyId);
            if(res is false) { return false; }
            var resData = await _notificationRepository.SaveChangesAsync();
            if(resData is -1) {return false; }
            return true;
        }
        public async Task<bool> NotifyAllUserAsync(string type, string content)
        {
            var resNotify =  await _notificationRepository.NotifyAllUserAsync(type, content);
            if (!resNotify) { return false; }
            var resSaveDatabase = await _notificationRepository.SaveChangesAsync();
            if (resSaveDatabase == -1) { return false; }
            return true;
        }
    }
}
