using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using ProjectManage.Infrastructure.Data;

namespace ProjectManage.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        ProjectDbContext _db;
        ILogger<ProjectRepository> _logger;
        
        public ProjectRepository( ProjectDbContext projectDbContext, 
            ILogger<ProjectRepository> logger) {
            _db = projectDbContext;
            _logger = logger;
            
        }



        public async Task<List<Project>?> GetAllProject()
        {
            try
            {
                var project = await _db.Projects
                     .Include(p => p.Leader)
                     .Include(p => p.ProjectMembers)
                     .Include(p => p.Tasks)
                     .Include(p => p.Events)
                     .AsNoTracking()
                     .ToListAsync();
                return project;
            }
            catch (Exception ex) {
                _logger.LogError("Loi Project Repository" + ex.Message.ToString());
                return null;
            }

        }

        public async Task<Project?> GetProject(int Id)
        {
            try
            {
                var project = await _db.Projects.FindAsync(Id);

                if (project is null)
                {
                    _logger.LogError("Cant find Project with Id: {0}", Id);
                    return null;
                }
                return project;
            }
            catch (Exception ex)
            {
                
                    _logger.LogError("loi: " + ex.Message.ToString());
                    return null;

            }
        }
        public async Task<bool> CreateAsync(Project newProject)
        {
            try
            {
                var res = await _db.Projects.AddAsync(newProject);
                if(res is  null)
                {
                    _logger.LogError("Cant not Create Project in Database");
                    return false;
                }
                
                _logger.LogInformation("Create Project Success!!!");
                return true;
            }
            catch (Exception ex) {
                _logger.LogError("Error: "+ex.Message.ToString());
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var projectDelete = await GetProject(id);
                if(projectDelete is null)
                {
                    return false;
                }
                _db.Projects.Remove(projectDelete);
                return true;
            }
            catch (Exception ex) {
                _logger.LogError("Loi: " + ex.Message.ToString());
                return false;
            }
           

        }

        public async Task<bool> UpdateAsync(int id, Project project)
        {
            try
            {
                var existing = await GetProject(id);
                if(existing is null)
                {
                    return false;
                }
                //projecUpdate = project;
                existing.Name = project.Name;
                existing.Description = project.Description;
                existing.Status = project.Status;
                existing.StartDate = project.StartDate;
                existing.EndDate = project.EndDate;
                existing.LeaderId = project.LeaderId;
                return true;

            }
            catch(Exception ex)
            {
                _logger.LogError("loi: "+ex.Message.ToString());
                return false;
            }
        }
        public async Task<int> SaveChangesAsync()
        {
            try
            {
                var res = await _db.SaveChangesAsync();
                _logger.LogInformation("Update Database");
                return res;
            }
            catch(Exception ex)
            {
                _logger.LogError("loi: " + ex.Message.ToString());
                return -1;
            }
           
            
        }

        public async Task<Project?> GetProjectDetail(int id)
        {
            var existing = await GetProject(id);
            if (existing is null)
            {
                return null; 
            }
            var projectDetail = await _db.Projects
                                    .Include(p => p.Leader)
                                    .Include(p => p.ProjectMembers)
                                    .Include(p=>p.Tasks)
                                    .FirstOrDefaultAsync(p=>p.Id==id);
            
            
            return projectDetail;
        }
    }
}
