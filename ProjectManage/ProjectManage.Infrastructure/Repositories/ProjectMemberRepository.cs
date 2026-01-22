using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectManage.Application.DTOs;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class ProjectMemberRepository : IProjectMemberRepository
    {
        ProjectDbContext _db;
        ILogger<ProjectMemberRepository> _logger;
        IProjectRepository _projectRepository;
        public ProjectMemberRepository(
            ProjectDbContext projectDbContext, 
            ILogger<ProjectMemberRepository> logger,
            IProjectRepository projectRepository)
        {
            _db = projectDbContext;
            _logger = logger;
            _projectRepository = projectRepository;
        }
       
        public async Task<bool> AddProjectMemberAsync(int projectID,ProjectMember member)
        {
            try
            {
                if(member.ProjectId != projectID)
                {
                    _logger.LogError("Member.ProjectID is not {0}", projectID);
                    return false;
                }
                var existing = await _projectRepository.GetProject(projectID);
                if (existing is null){return false;}

                var projectDetail = await _projectRepository.GetProjectDetail(projectID);
                var projectMembers = projectDetail!.ProjectMembers;
                var isProjectContainMember = projectMembers.Any(m=>m.UserId==member.UserId);
                if (isProjectContainMember)
                {
                    _logger.LogError("Member Already Exis in Project!!!");
                    return false;
                }
                var users = _db.Users;
                var isUserExist = await users.FirstOrDefaultAsync(u=>u.Id==member.UserId);
                if(isUserExist is null)
                {
                    _logger.LogError("User with ID: {0} is not Exist", member.UserId);
                    _logger.LogError("ProjctMembers need Add an Alreay Exist User");
                    return false;
                }
                member.JoinedAt = DateTime.Now;
                projectMembers.Add(member);
                //isUserExist.Projects.Add(existing);
                await SaveChangesAsync();
                return true;

                
            }
            catch (Exception ex) {
            
                _logger.LogError("Loi: "+ex.Message);
                return false;   
            }
        
            
        }

        public async Task<bool> DeleteProjectMemberAsync(int projectID, int userID)
        {
            try
            {
                var projectDetail = await _projectRepository.GetProjectDetail(projectID);
                if (projectDetail is null) { return false; }
              
                var projectMembers = projectDetail!.ProjectMembers;
                var proMember = projectMembers.FirstOrDefault(m => m.UserId == userID);
                if (proMember is null)
                {
                    _logger.LogError("No Member with ID: " + userID);
                    return false;
                }
                var user = await _db.Users.FindAsync(userID);
                projectMembers.Remove(proMember);
                user?.Projects.Remove(projectDetail);
                _logger.LogInformation("Delete Member with ID: {0}", userID);
                return true;

            }
            catch(Exception ex)
            {
                _logger.LogError("Loi: "+ex.Message.ToString());
                return false;
            }
            
        }

        public async Task<IEnumerable<ProjectMember>?> ProjectMembersAsync(int projectID)
        {
            try
            {
                var projectMembers = await _db.ProjectMembers
                    .Include(pm => pm.User)
                    .Where(pm => pm.ProjectId == projectID)
                    .ToListAsync();
                if(projectMembers.Count is 0)
                {
                    _logger.LogError("Project with ProjectID: {0} is not Exist", projectID);
                    return null;
                }
                return projectMembers;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi: "+ex.Message.ToString());
                return null;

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
            catch (Exception ex)
            {
                _logger.LogError("loi: " + ex.Message.ToString());
                return -1;
            }
        }

        public async Task<List<Project>?> GetAllProjectFromUser(int userId)
        {
            try
            {
                var projectIds = await _db.ProjectMembers
                               .Where(pm => pm.UserId == userId).ToListAsync();
                var projects = new List<Project>();
                foreach (var p in projectIds)
                {

                    var project = await _projectRepository.GetProjectDetail(p.ProjectId);
                    if (project is not null) { projects.Add(project); }
                }
                return projects;
            }
            catch(Exception ex)
            {
                _logger.LogError("loi " + ex.Message.ToString());
                return null;
            }
           
        }

        public async Task<List<User>?> GetAvailableUsersAsync(int projectId)
        {
            try
            {
               
                var projectMembers = from pm in _db.ProjectMembers
                                    where pm.ProjectId == projectId
                                    select pm;
                if (!projectMembers.Any())
                {
                   
                    return await _db.Users.ToListAsync();

                }
                var availableUsers =
                        from u in _db.Users
                        join pm in projectMembers
                        on u.Id equals pm.UserId into gj
                        from x in gj.DefaultIfEmpty()
                        where x == null
                        select u;
               
                return await availableUsers.ToListAsync();
            }
            catch (Exception ex)
            {
               _logger.LogError("Loi "+ex.Message.ToString());
                return null;
            }

               
                   


        }
    }
}
