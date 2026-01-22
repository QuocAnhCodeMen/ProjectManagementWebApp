using ProjectManage.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface IChatRoomService
    {
        Task<bool> CreateChatRoomAsync(ChatRoomCreateDto chatRoomDto);
        Task<bool> UpdateChatRoomAsync(int roomId,ChatRoomUpdateDto chatRoomUpdateDto);
        Task<bool> DeleteChatRoomAsync(int roomId);
        Task<List<ChatRoomlistDto>> GetAllChatRooms();
        Task<List<ChatRoomlistDto>?> GetAllChatRoomsInProject(int projectId);
        Task<int> GetRoomIdFromProject(int projectId);
    }
}
