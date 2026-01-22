using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Services
{
   
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IMapper _mapper;
        public RoleService(IRoleRepository roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
                
        }

        public async Task<bool> AddRoleForUserAsync(int userId, int roleId)
        {
            var resAdd = await _roleRepository.AddRoleForUserAsync(userId, roleId);
            if(resAdd is false) { return false; }
            var resSaveData = await _roleRepository.SaveChangesAsync();
            if(resSaveData is -1) { return false; }
            return true;
        }

        public async Task<List<RoleDto>?> GetAllRole()
        {
            var roles = await _roleRepository.GetRolesAsync();
            if(roles is null) { return null; }
            var roleDto = _mapper.Map<List<RoleDto>>(roles);
            return roleDto;
        }

        public async Task<List<RoleDto>?> GetAllRoleFromUser(int userId)
        {
            var rolesRes = await _roleRepository.GetAllRoleFromUser(userId);
            if (rolesRes is null) { return null; }
            var rolesDto = _mapper.Map<List<RoleDto>>(rolesRes);
            return rolesDto;
        }

        public async Task<bool> RemoveRoleFromUserAsync(int userId, int roleId)
        {
            var resRemove = await _roleRepository.RemoveRoleFromUserAsync(userId, roleId);
            if (resRemove is false) { return false; }
            var resSaveData = await _roleRepository.SaveChangesAsync();
            if (resSaveData is -1) { return false; }
            return true;
        }
    }
}
