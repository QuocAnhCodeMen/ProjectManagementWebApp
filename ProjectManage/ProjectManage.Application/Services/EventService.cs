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
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;
        private readonly IEventNotifyUnitOfWork _eventNotifyUnitOfWork;
        public EventService(IEventRepository eventRepository, 
            IMapper mapper,
            IEventNotifyUnitOfWork eventNotifyUnitOfWork
            )
        {
            _eventRepository = eventRepository;
            _mapper = mapper;
            _eventNotifyUnitOfWork = eventNotifyUnitOfWork;
        }
        public async Task<bool> AddParticationAsync(int eventId, int userId)
        {
            var resAdd = await _eventRepository.AddParticationAsync(eventId, userId);
            if(resAdd is false) { return false; }
            var resData = await _eventRepository.SaveChangesAsync();
            if(resData is -1) { return false; }
            return true;

        }

        public async Task<bool> CreateEventAndNotifyAllUsersAsync(EventCreateDto createDto, string type, string content)
        {
            await _eventNotifyUnitOfWork.BeginTransactionAsync();
            try
            {
                var eventEntity = _mapper.Map<Event>(createDto);
                var resCreateEvent = await _eventNotifyUnitOfWork
                    ._eventRepository.CreateEventAsync(eventEntity);
                if (resCreateEvent is false) { 
                    await _eventNotifyUnitOfWork.RollBackAsync();
                    return false; 
                }
                var resNotify = await _eventNotifyUnitOfWork
                    ._notificationRepository.NotifyAllUserAsync(type, content);
                if (resNotify is false) { 
                    await _eventNotifyUnitOfWork.RollBackAsync();   
                    return false;
                
                }
                await _eventNotifyUnitOfWork.SaveChangesAsync();
                await _eventNotifyUnitOfWork.CommitAsync();
                return true;
            }
            catch  {
                
                await _eventNotifyUnitOfWork.RollBackAsync();
                return false;
            }
        }

        public async Task<bool> CreateEventAsync(EventCreateDto createDto)
        {
            var eventEntity = _mapper.Map<Event>(createDto);
            var resCreate = await _eventRepository.CreateEventAsync(eventEntity);
            if(resCreate is false) {return false; }
            var resData = await _eventRepository.SaveChangesAsync();
            if (resData is -1) { return false; }
            return true;
        }

        public async Task<bool> DeleteEventAsync(int eventId)
        {
            var resDelete = await _eventRepository.DeleteEventAsync(eventId);
            if (resDelete is false) { return false; }
            var resData = await _eventRepository.SaveChangesAsync();
            if (resData is -1) {return false; }
            return true;
        }

        public async Task<List<EventListDto>?> GetAllEvent()
        {
            var events = await _eventRepository.GetAllEvent();
            if (events is null) { return null; }
            var eventsDto = _mapper.Map<List<EventListDto>>(events);
            return eventsDto;
        }

        public async Task<List<UserListDto>?> GetAllParticipants(int eventId)
        {
            var participants = await _eventRepository.GetAllParticipants(eventId);
            if (participants is null) {return null; }
            var participantsDto = _mapper.Map<List<UserListDto>>(participants);
            return participantsDto;
        }

        public async Task<EventDetailDto?> GetEventDetail(int eventId)
        {
            var eventEntity = await _eventRepository.GetEventDetail(eventId);
            if (eventEntity is null) { return null; }
            var eventDto = _mapper.Map<EventDetailDto>(eventEntity);
            return eventDto;
        }

        public async Task<bool> RemoveParticipantAsync(int eventId, int userId)
        {
            var res = await _eventRepository
                .RemoveParticipantAsync(eventId, userId);
            if(res is false) { return false; }
            var resData = await _eventRepository.SaveChangesAsync();
            if(resData is -1) { return false; }
            return true;

        }

        public async Task<bool> UpdateEventAsync(int eventId, EventUpdateDto updateDto)
        {
            var eventEntity = _mapper.Map<Event>(updateDto);
            var resUpdate = await _eventRepository.UpdateEventAsync(eventId, eventEntity);
            if(resUpdate is false) { return false; }
            var resData = await _eventRepository.SaveChangesAsync();
            if(resData is -1) { return false; }
            return true;
        }
    }
}
