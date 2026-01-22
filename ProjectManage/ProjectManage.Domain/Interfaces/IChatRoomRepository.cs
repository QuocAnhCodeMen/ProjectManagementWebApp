using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Domain.Interfaces
{
    public interface IChatRoomRepository
    {
        Task<bool> CreateChatRoomAsync(ChatRoom chatRoom);
        Task<bool> DeleteChatRoomAsync(int roomId);
        Task<bool> UpdateChatRoomAsync(int roomId, ChatRoom chatRoomNewValue);
        Task<List<ChatRoom>?> GetAllChatRoomsInProjectAsync(int projectId);
        Task<List<ChatRoom>> GetAllChatRoomAsync();
        Task<int> GetRoomIdFromProject(int projectId);
        Task<int> SaveChangesAsync();
    }
}
