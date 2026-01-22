using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Mapping
{
    public class UserMapper:Profile
    {
        public UserMapper() {
        
            CreateMap<User, UserSummaryDto>().ReverseMap();
            CreateMap<User, UserListDto>();
            CreateMap<UserCreateDto, User>()
                .ForMember(d=>d.CreatedAt,opt=>opt.MapFrom(_=> DateTime.Now));
            CreateMap<UserUpdateDto, User>();
            CreateMap<User, UserDetailDto>()
                //.ForMember(d => d.Projects, opt => opt.MapFrom(s => s.Projects.ToList()))
                .ForMember(d=>d.Roles, opt=>opt.MapFrom(s=>s.Roles.ToList()));
            CreateMap<User, UserAccountDto>()
               .ForMember(d => d.Roles, opt => opt.MapFrom(s => s.Roles.ToList()));

            CreateMap<User, UserLoginResultDto>()
                .ForMember(d => d.Roles, opt => opt.MapFrom(s => s.Roles.ToList()));

        }
    }
}
