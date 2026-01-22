using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Domain.Interfaces
{
    public interface IEventRepository
    {
        Task<List<Event>?> GetAllEvent();
        Task<Event?> GetEventDetail(int eventId);
        Task<bool> CreateEventAsync(Event eevent);
        Task<bool> UpdateEventAsync(int eventId, Event eevent);
        Task<bool> DeleteEventAsync(int eventId);

        Task<List<User>?> GetAllParticipants(int eventId);
        Task<bool> AddParticationAsync(int eventId, int userId);
        Task<bool> RemoveParticipantAsync(int eventId, int userId);
        Task<int> SaveChangesAsync();

        


    }
}
