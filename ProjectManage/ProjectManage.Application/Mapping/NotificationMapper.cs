using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Mapping
{
    public class NotificationMapper:Profile
    {
        public NotificationMapper() {
            CreateMap<NotificationCreateDto, Notification>()
                .ForMember(d => d.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now));
            CreateMap<Notification, NotificationListDto>();
        }
    }
}
