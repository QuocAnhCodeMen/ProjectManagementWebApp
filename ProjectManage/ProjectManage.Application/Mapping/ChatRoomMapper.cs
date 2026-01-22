using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;


namespace ProjectManage.Application.Mapping
{
    public class ChatRoomMapper : Profile
    {
        public ChatRoomMapper() { 
        
            CreateMap<ChatRoomCreateDto, ChatRoom>()
                .ForMember(d=>d.CreatedAt,opt=>opt.MapFrom(_=>DateTime.Now));
            
            CreateMap<ChatRoomUpdateDto, ChatRoom>();
            CreateMap<ChatRoom, ChatRoomlistDto>();
        }
    }
}
