using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly ProjectDbContext _projectDb;
        private readonly ILogger<EventRepository> _logger;
        public EventRepository(ProjectDbContext projectDb, ILogger<EventRepository> logger)
        {
            _projectDb = projectDb;
            _logger = logger;
        }



        public async Task<bool> CreateEventAsync(Event eevent)
        {
            try
            {
                var createdUser = await _projectDb.Users
                                .FindAsync(eevent.CreatedBy);
                //var projectRelated = await _projectDb.Projects
                //    .FindAsync(eevent.RelatedProjectId);

                if (createdUser is null)
                {
                    _logger.LogError("createdUser{Id} not Exist", eevent.CreatedBy);
                    return false;
                }
                //if (projectRelated is null)
                //{
                //    _logger.LogError("projectRelated{Id} not Exist", eevent.RelatedProjectId);
                //    return false;
                //}
                _projectDb.Events.Add(eevent);
                _logger.LogInformation("Add Event");
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }
        }

        public async Task<bool> DeleteEventAsync(int eventId)
        {
            try
            {
                var eventt = await GetEventDetail(eventId);
                if (eventt is null) { return false; }
                _projectDb.Events.Remove(eventt);
                _logger.LogInformation("Remove Event {eventId}", eventId);
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }      
        }

        public async Task<List<Event>?> GetAllEvent()
        {
            try
            {
                var events = await _projectDb.Events.ToListAsync();
                if (events.Any() is false)
                {
                    _logger.LogError("No Event");
                    return null;
                }
                return events;

            }
            catch (Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }
        }
        public async Task<List<User>?> GetAllParticipants(int eventId)
        {
            try
            {
                var eevent = await GetEventDetail(eventId);
                if (eevent is null){ return null; }
                var participants = eevent.Users.ToList();
                return participants;
            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                return null; 
            }

        }
        public async Task<Event?> GetEventDetail(int eventId)
        {
            try
            {
                var eevent = await _projectDb.Events
                   .Include(ev => ev.Users)
                   .FirstAsync(ev => ev.Id == eventId);
                if (eevent is null)
                {
                    _logger.LogError("No Event{0}", eventId);
                    return null;
                }
                return eevent;
            }
            catch (Exception ex) {

                _logger.LogError("Loi " + ex.Message.ToString());
                return null;
            }

        }
        public async Task<bool> AddParticationAsync(int eventId, int userId)
        {
            try
            {
                var eevent = await GetEventDetail(eventId);
                if (eevent is null)
                {
                    return false;
                }
                var user = await _projectDb.Users.FindAsync(userId);
                if (user is null)
                {
                    _logger.LogError("User{0} not Exist", userId);
                    return false;
                }
                var particapants = await GetAllParticipants(eventId);
                var participant = particapants?.Find(u => u.Id == userId);
                if (participant is not null)
                {
                    _logger.LogError("user{0} alreay Exist", userId);
                    return false;
                }
                eevent.Users.Add(user);
                _logger.LogInformation("Add User{0} to Event{1}", userId, eventId);
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("loi " + ex.Message.ToString());
                return false;
            }
            
        }
        public async Task<bool> RemoveParticipantAsync(int eventId, int userId)
        {
            try
            {
                var eevent = await GetEventDetail(eventId);
                //Console.WriteLine(eevent?.Title??"No Tiltle");
                if (eevent is null) { return false; }
                var participants = await GetAllParticipants(eventId); //eevent.Users;
                //var particaipant = participants?
                //    .FirstOrDefault(u => u.Id == userId);
                var participant = participants?.Find(u => u.Id == userId);
                if (participant is null)
                {
                    _logger.LogError("not Particapant{0}", userId);
                    return false;
                }
                eevent.Users.Remove(participant);
                _logger.LogInformation("Remove Participant{0}", userId);
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            try
            {
                var res = await _projectDb.SaveChangesAsync();
                _logger.LogInformation("Update Database Success!!");
                return res;
            }
            catch (Exception ex) {
                _logger.LogError("Update Database Faild!!!");
                _logger.LogError("loi " + ex.Message.ToString());
                return -1;
            }
        }

        public async Task<bool> UpdateEventAsync(int eventId, Event eevent)
        {
            try
            {
                var eventt = await GetEventDetail(eventId);
                if (eventt is null) { return false; }
                eventt.Title = eevent.Title;
                eventt.Description = eevent.Description;
                eventt.StartTime = eevent.StartTime;
                eventt.EndTime = eevent.EndTime;
                eventt.CreatedBy = eevent.CreatedBy;
                eventt.RelatedProjectId = eevent.RelatedProjectId;
                _logger.LogInformation("Update Event");
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }
        }
    }
}
