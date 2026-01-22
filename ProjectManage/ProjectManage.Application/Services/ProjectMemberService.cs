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
    public class ProjectMemberService : IProjectMemberService
    {
        private readonly IProjectMemberRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly IProjectMemberNotifyUnitOfWork _projectMemberNotifyUnitOfWork;
        public ProjectMemberService(IProjectMemberRepository repository, 
            IMapper mapper,
            IUserService userService,
            IProjectMemberNotifyUnitOfWork projectMemberNotifyUnitOfWork
            )
        {
            _repository = repository;
            _mapper = mapper;
            _userService = userService;
            _projectMemberNotifyUnitOfWork = projectMemberNotifyUnitOfWork;
        }

        public async Task<bool> AddProjectMemberAsync(int ProjectId, AddProjectMemberDto memberDto)
        {
            var member = _mapper.Map<ProjectMember>(memberDto);
            member.ProjectId = ProjectId;
            var res = await _repository.AddProjectMemberAsync(ProjectId, member);
            return res;
        }

        public async Task<IEnumerable<ProjectMemberDto>?> GetProjectMembersAsync(int ProjectId)
        {
            var members = await _repository.ProjectMembersAsync(ProjectId);
            if (members is null)
            {
                return null;
            }
            var resMapper = _mapper.Map<List<ProjectMemberDto>>(members);
            foreach(var member in resMapper)
            {
                var user = await _userService.GetUserDetailAsync(member.UserId);
                member.UserName = user?.UserName??"";
            }
            return resMapper;
           
        }

        public async Task<bool> RemoveProjectMemberAsync(int ProjectId, int UserId)
        {
            var resRemove =  await _repository.DeleteProjectMemberAsync(ProjectId, UserId);
            if (!resRemove) { return false; }
            var resSaveData = await _repository.SaveChangesAsync();
            if(resSaveData == -1) {  return false; }
            return true;
        }
        public async Task<List<ProjectSmallDetailDto>?> GetAllProjectFromUser(int userId)
        {
            var project = await _repository.GetAllProjectFromUser(userId);
            if(project is null) { return null; }
            var projectDto = _mapper.Map<List<ProjectSmallDetailDto>>(project);
            return projectDto;
        }

        public async Task<List<UserListDto>?> GetAvailableUsersAsync(int projectId)
        {
            var users = await _repository.GetAvailableUsersAsync(projectId);
            if(users is null) { return null;}
            var userListDto = _mapper.Map<List<UserListDto>>(users);
            return userListDto;
        }

        public async Task<bool> AddMemberAndNotifyAsync(int projectId, AddProjectMemberDto memberDto)
        {
            await _projectMemberNotifyUnitOfWork.BeginTransactionAsync();
            try
            {
                var memberEntity = _mapper.Map<ProjectMember>(memberDto);
                memberEntity.ProjectId = projectId;
                var resAddMember = await _projectMemberNotifyUnitOfWork
                    ._projectMemberRepo.AddProjectMemberAsync(projectId,memberEntity);
                if (!resAddMember) { 
                    await _projectMemberNotifyUnitOfWork.RollbackTransactionAsync();
                    return false;
                }
                var notifyCreateDto = new NotificationCreateDto()
                {
                    UserId = memberDto.UserId,
                    Type = "Project",
                    Content = $"Add to Project{projectId}"
                };
                var notifyEntity = _mapper.Map<Notification>(notifyCreateDto);
                var resNotify = await _projectMemberNotifyUnitOfWork
                    ._nofityRepo.CreateNotifyAsync(notifyEntity);
                if (!resNotify) {
                    await _projectMemberNotifyUnitOfWork.RollbackTransactionAsync();
                    return false;
                }
                await _projectMemberNotifyUnitOfWork.SaveChangesAsync();
                await _projectMemberNotifyUnitOfWork.CommitTransactionAsync();
                return true;
            }
            catch {
                await _projectMemberNotifyUnitOfWork.RollbackTransactionAsync();
                return false;
            }
        }
        public async Task<bool> RemoveMemberAndNotifyAsync(int projectId, int userId)
        {
            await _projectMemberNotifyUnitOfWork.BeginTransactionAsync();
            try
            {
                var resRemove = await _projectMemberNotifyUnitOfWork
                    ._projectMemberRepo.DeleteProjectMemberAsync(projectId, userId);
                if (!resRemove) {
                    await _projectMemberNotifyUnitOfWork.RollbackTransactionAsync();
                    return false;
                
                }
                var notifyCreateDto = new NotificationCreateDto()
                {
                    UserId = userId,
                    Type = "Project",
                    Content = $"Remove from Project{projectId}"
                };
                var notifyEntity = _mapper.Map<Notification>(notifyCreateDto);
                var resNotify = await _projectMemberNotifyUnitOfWork
                    ._nofityRepo.CreateNotifyAsync(notifyEntity);
                if (!resNotify) {
                    await _projectMemberNotifyUnitOfWork.RollbackTransactionAsync();
                    return false;
                }
                await _projectMemberNotifyUnitOfWork.SaveChangesAsync();
                await _projectMemberNotifyUnitOfWork.CommitTransactionAsync();
                return true;

            }
            catch
            {
                await _projectMemberNotifyUnitOfWork.RollbackTransactionAsync();
                return false;
            }
        }
    }
}
