using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Mapping
{
    public class ResourceMapper:Profile
    {
        public ResourceMapper() { 
        
            CreateMap<Resource, ResourceUploadDto>().ReverseMap();
            CreateMap<Resource, ResourceDetailDto>().ReverseMap();
        }
    }
}
