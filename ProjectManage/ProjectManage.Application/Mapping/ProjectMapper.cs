using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjectManage.Application.Mapping
{
    public class ProjectMapper: Profile
    {
       public ProjectMapper() {

            CreateMap<Project, ProjectListDTO>()
           .ForMember(d => d.LeaderName,
               opt => opt.MapFrom(s => s.Leader != null ? s.Leader.UserName : null))
           .ForMember(d => d.MemberCount,
               opt => opt.MapFrom(s => s.ProjectMembers.Count))
           .ForMember(d => d.TaskCount,
               opt => opt.MapFrom(s => s.Tasks.Count))
           .ForMember(d => d.EventCount,
               opt => opt.MapFrom(s => s.Events.Count));

            CreateMap<Project, ProjectUpdateDto>().ReverseMap();
            CreateMap<Project, ProjectCreateDto>().ReverseMap();
            CreateMap<Project, ProjectDetailDto>().ReverseMap();
            CreateMap<Project, ProjectSmallDetailDto>();

        }
    }
}
