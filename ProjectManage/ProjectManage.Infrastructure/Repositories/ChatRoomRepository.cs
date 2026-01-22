using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class ChatRoomRepository : IChatRoomRepository
    {
        private readonly ProjectDbContext _projectDb;
        private readonly ILogger<ChatMessageRepository> _logger;
        private readonly IProjectRepository _projectRepository;

        public ChatRoomRepository(ProjectDbContext projectDb, ILogger<ChatMessageRepository> logger, IProjectRepository projectRepository)
        {
            _projectDb = projectDb;
            _logger = logger;
            _projectRepository = projectRepository;
        }

        public async Task<bool> CreateChatRoomAsync(ChatRoom chatRoom)
        {
            try
            {
                if (chatRoom.ProjectId is null)
                {
                    _logger.LogError("ProjectId is null");
                    return false;
                }
                var isProjectExist = await _projectRepository
                    .GetProject((int)chatRoom.ProjectId);
                if (isProjectExist is null)
                {
                    _logger.LogError("Project{0} not Exist", chatRoom.ProjectId);
                    return false;
                }
                _projectDb.ChatRooms.Add(chatRoom);
                _logger.LogInformation("Create ChatRoom Success!!!");
                return true;
            }
            catch (Exception ex) {
                _logger.LogError("loi " + ex.Message.ToString());
                return false;
            }
            
        }

        public async Task<bool> DeleteChatRoomAsync(int roomId)
        {
            try
            {
                var chatRoom = await _projectDb.ChatRooms
                                    .FindAsync(roomId);
                if (chatRoom is null)
                {
                    _logger.LogError("RoomId{0} not Exist", roomId);
                    return false;
                }
                _projectDb.ChatRooms.Remove(chatRoom);
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }

        }

        public async Task<List<ChatRoom>> GetAllChatRoomAsync()
        {
            return await _projectDb.ChatRooms.ToListAsync();
        }

        public async Task<List<ChatRoom>?> GetAllChatRoomsInProjectAsync(int projectId)
        {
            try
            {
                var chatRoomsInProject = await _projectDb.ChatRooms
                                        .Where(room => room.ProjectId == projectId)
                                        .ToListAsync();
                if (chatRoomsInProject.Any() is false)
                {
                    _logger.LogError("ProjectId{0} dont have any Rooms", projectId);
                    return null;
                }
                return chatRoomsInProject;

            }
            catch(Exception ex)
            {
                _logger.LogError("loi " + ex.Message.ToString());
                return null;
            }
            
        }

        public async Task<int> GetRoomIdFromProject(int projectId)
        {
            try
            {
                var room = await _projectDb.ChatRooms.FirstOrDefaultAsync(room => room.ProjectId == projectId);
                if (room is null)
                {
                    _logger.LogError("No room in Project{id}", projectId);
                    return -1;
                }
                return room.Id;
            }
            catch (Exception ex) {
                _logger.LogError("loi " + ex.Message.ToString());
                return -1;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            try
            {
                var res = await _projectDb.SaveChangesAsync();
                _logger.LogInformation("Update Database Success!!");
                return res;
            }
            catch(Exception ex)
            {
                _logger.LogError("loi "+ex.Message.ToString());
                return -1;
            }
        }

        public async Task<bool> UpdateChatRoomAsync(int roomId, ChatRoom chatRoomNewValue)
        {
            try
            {
                var chatRoom = await _projectDb.ChatRooms
                                    .FindAsync(roomId);
                if (chatRoom is null)
                {
                    _logger.LogError("RoomId{0} not Exist", roomId);
                    return false;
                }
                chatRoom.ProjectId = chatRoomNewValue.ProjectId;
                chatRoom.Name = chatRoomNewValue.Name;
                return true;
            }
            catch (Exception ex) {

                _logger.LogError("loi " + ex.Message.ToString());
                return false;
            }
            
        }
    }

    
}
