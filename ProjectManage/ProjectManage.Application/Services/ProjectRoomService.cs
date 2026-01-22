using AutoMapper;
using Microsoft.Extensions.Logging;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Services
{

    public class ProjectRoomService : IProjectRoomService
    {
        private IProjectRoomUnitOfWork _projectRoomUoW;
        private IMapper _mapper;
        private ILogger<ProjectRoomService> _logger;
        
        public ProjectRoomService(IProjectRoomUnitOfWork projectRoomUnitOfWork,
            IMapper mapper, ILogger<ProjectRoomService> logger)
        {
            _projectRoomUoW = projectRoomUnitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<bool> CreateProjectAndRoomAsync(ProjectCreateDto createDto)
        {
            await _projectRoomUoW.BeginTransactionAsync();
            try
            {
                var project = _mapper.Map<Project>(createDto);
                var res = await _projectRoomUoW._projectRepository.CreateAsync(project);
                if (!res)
                {
                    await _projectRoomUoW.RollbackAsync();
                    return false;
                }
                await _projectRoomUoW.SaveChangesAsync();
                var allProject = await _projectRoomUoW._projectRepository.GetAllProject();
                var lastProject = allProject?.Last();
                var chatRoom = new ChatRoom() { Name = $"Project{lastProject?.Id} Room", CreatedAt = DateTime.Now, ProjectId = lastProject?.Id };

                var res02 = await _projectRoomUoW._chatRoomRepository.CreateChatRoomAsync(chatRoom);
                if (!res02) {
                    await _projectRoomUoW.RollbackAsync();
                    return false; 
                }
                await _projectRoomUoW.SaveChangesAsync();
                await _projectRoomUoW.CommitAsync();
                return true;

            }
            catch (Exception ex) {
                _logger.LogError("Loi " + ex.Message.ToString());
                await _projectRoomUoW.RollbackAsync();
                return false;
            }
           
        }
    }
}
