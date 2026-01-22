using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Domain.Interfaces
{
    public interface IProjectRepository
    {
        Task<List<Project>?> GetAllProject();
        Task<Project?> GetProjectDetail(int id);
        Task<bool> CreateAsync(Project newProject);
        Task<bool> UpdateAsync(int id, Project project);
        Task<bool> DeleteAsync(int id);
        Task<int> SaveChangesAsync();
        Task<Project?> GetProject(int Id);

    }
}
