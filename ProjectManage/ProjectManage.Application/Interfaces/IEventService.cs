using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface IEventService
    {
        Task<List<EventListDto>?> GetAllEvent();
        Task<EventDetailDto?> GetEventDetail(int eventId);
        Task<bool> CreateEventAsync(EventCreateDto createDto);
        Task<bool> UpdateEventAsync(int eventId, EventUpdateDto updateDto);
        Task<bool> DeleteEventAsync(int eventId);

        Task<List<UserListDto>?> GetAllParticipants(int eventId);
        Task<bool> AddParticationAsync(int eventId, int userId);
        Task<bool> RemoveParticipantAsync(int eventId, int userId);

        Task<bool> CreateEventAndNotifyAllUsersAsync(EventCreateDto createDto, string type, string content);
    }
}
