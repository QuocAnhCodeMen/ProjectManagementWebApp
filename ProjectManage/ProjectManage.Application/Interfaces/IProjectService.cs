using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface IProjectService
    {
        Task<List<ProjectListDTO>?> GetAllProject();
        Task<bool> CreateProjectAsync(ProjectCreateDto createDto);
        Task<int> SaveChangeAsync();
        Task<bool> UpdateAsync(int id, ProjectUpdateDto projectDto);
        Task<bool> DeleteAsync(int id);
        Task<ProjectDetailDto?> GetProjectDetailById(int id);
    }
}
