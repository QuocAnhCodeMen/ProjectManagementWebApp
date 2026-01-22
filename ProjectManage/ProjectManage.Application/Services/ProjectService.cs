using AutoMapper;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Services
{
    public class ProjectService: IProjectService
    {
        private readonly IMapper _mapper;
        private readonly IProjectRepository _projectRepository;
        private readonly IChatRoomService _chatRoomService;
      
        public ProjectService(IMapper mapper, 
            IProjectRepository projectRepository,
            IChatRoomService chatRoomService
            )
        {
            _mapper = mapper;
            _projectRepository = projectRepository;
            _chatRoomService = chatRoomService;
           
        }
        public async Task<bool> CreateProjectAsync(ProjectCreateDto createDto)
        {
            var newProject = _mapper.Map<Project>(createDto);
            var resCreate = await _projectRepository.CreateAsync(newProject);
            if(resCreate is false) { return false; }
            var resData= await SaveChangeAsync();
            if(resData is -1) {  return false; }
            return true;
        }

        public async Task<List<ProjectListDTO>?> GetAllProject()
        {
            var projects = await _projectRepository.GetAllProject();
            return projects is null 
                ? null 
                : _mapper.Map<List<ProjectListDTO>>(projects);
        }
        public async Task<bool> UpdateAsync(int id, ProjectUpdateDto projectDto)
        {
            var project = _mapper.Map<Project>(projectDto);
            var resUpdate= await _projectRepository.UpdateAsync(id, project);
            if(resUpdate is false) {return false;}
            var resData = await SaveChangeAsync();
            if(resData is -1) {return false;}
            return true;
        }
        public async Task<int> SaveChangeAsync()
        {
            
            return await _projectRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var resDelete= await _projectRepository.DeleteAsync(id); 
            if(resDelete is false) { return false; }
            var resData = await SaveChangeAsync();
            if (resData is -1) { return false; }
            return true;
        }   

        public async Task<ProjectDetailDto?> GetProjectDetailById(int id)
        {


            var res = await _projectRepository.GetProjectDetail(id);
            if (res is null) return null;
            var projectDetailDto = _mapper.Map<ProjectDetailDto>(res);
            projectDetailDto.Members = _mapper.Map<List<ProjectMemberDto>>(res.ProjectMembers);
            projectDetailDto.ChatRoomId = await _chatRoomService.GetRoomIdFromProject(id);
            return projectDetailDto;

        }
    }
}
