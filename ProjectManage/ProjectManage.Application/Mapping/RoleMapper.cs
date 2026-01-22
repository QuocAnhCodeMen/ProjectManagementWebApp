using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Mapping
{
    public class RoleMapper : Profile
    {
        public RoleMapper() {

            CreateMap<Role, RoleDto>();
        
        }
    }
}
