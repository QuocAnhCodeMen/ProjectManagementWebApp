using AutoMapper;
using ProjectManage.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace ProjectManage.Application.Mapping
{
    public class TaskMapper:Profile
    {
        public TaskMapper() {

            CreateMap<Domain.Entities.Task, TaskListDto>();
            CreateMap<Domain.Entities.Task, TaskDetailDto>();
            CreateMap<TaskCreateDto, Domain.Entities.Task>()
                .ForMember(t => t.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now));
                
            CreateMap<Domain.Entities.Task, TaskUpdateDto>().ReverseMap();


        }
    }
}
