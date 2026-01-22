using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Mapping
{
    public class EventMapper : Profile
    {
        public EventMapper() { 
        
            CreateMap<Event, EventListDto>();
            CreateMap<EventCreateDto, Event>();
            CreateMap<EventUpdateDto, Event>();
            CreateMap<Event, EventDetailDto>()
                .ForMember(d => d.Participants, opt => opt.MapFrom(s => s.Users));
            

        }
    }
}
