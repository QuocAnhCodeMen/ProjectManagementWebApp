using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Domain.Interfaces
{
    public interface IChatMessageRepository
    {
        Task<bool> CreateChatMessageAsync(ChatMessage chatMessage);
        Task<List<ChatMessage>?> GetAllMessageInProjectAsync(int roomId);
    }
}
