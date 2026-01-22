using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Mapping
{
    public class ChatMessageMapper:Profile
    {
        public ChatMessageMapper() {

            CreateMap<ChatMessage, ChatMessageDto>().ReverseMap();
        }
    }
}
