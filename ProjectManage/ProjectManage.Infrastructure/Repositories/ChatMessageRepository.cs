using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class ChatMessageRepository : IChatMessageRepository
    {
        private readonly ILogger<ChatMessageRepository> _logger;
        private readonly ProjectDbContext _projectDb;
        public ChatMessageRepository(ILogger<ChatMessageRepository> logger,
            ProjectDbContext projectDb)
        {
            _logger = logger;
            _projectDb = projectDb;
                
        }

        public async Task<bool> CreateChatMessageAsync(ChatMessage chatMessage)
        {
            try
            {
                var roomChat = await _projectDb.ChatRooms.FindAsync(chatMessage.RoomId);
                if(roomChat is null)
                {
                    _logger.LogError("Room{0} is not Exist", chatMessage.RoomId);
                    return false;
                }
               
                var isRoomMemberExist = await _projectDb.ProjectMembers
                    .FirstOrDefaultAsync(pm => pm.ProjectId == roomChat.ProjectId && pm.UserId == chatMessage.SenderId);
                if (isRoomMemberExist is null )
                {

                    _logger.LogError("Project{0} or Sender{1} not Exist!!!", chatMessage.RoomId, chatMessage.SenderId);
                    return false;
                }
                _projectDb.ChatMessages.Add(chatMessage);
                var res = await SaveChangesAsync();
                if (res == -1) {return false;}
                _logger.LogInformation("Add Message Success!!!");
                return true;
            }
            catch (Exception ex) {

                _logger.LogError("Loi " + ex.Message.ToString());
                return false;
            }

            
        }

        public async Task<List<ChatMessage>?> GetAllMessageInProjectAsync(int roomId)
        {
            try
            {
                var isRoomExist = await _projectDb.ChatMessages.FirstOrDefaultAsync(cm => cm.RoomId == roomId);
                if (isRoomExist is null) {

                    _logger.LogError("Room {0} not Exist", roomId);
                    return null;
                }
                var chatMessages = await _projectDb.ChatMessages
                         .Where(cm => cm.RoomId == roomId).ToListAsync();
                return chatMessages; 
            }
            catch(Exception ex)
            {
                _logger.LogError("Loi "+ex.Message.ToString());
                return null;
            }

        }

        public async Task<int> SaveChangesAsync()
        {
            try
            {
                _logger.LogInformation("Update Database Success!!");
                return await _projectDb.SaveChangesAsync();
                
            }
            catch(Exception ex) {

                _logger.LogError("Update Database Fail!!!");
                _logger.LogError("loi " + ex.Message.ToString());
                return -1;
            }
        }
    }
}
