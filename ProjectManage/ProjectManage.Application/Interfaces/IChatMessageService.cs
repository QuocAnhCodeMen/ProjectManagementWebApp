using ProjectManage.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface IChatMessageService
    {
        Task<bool> CreateChatMessageAsync(ChatMessageDto chatMessageDto);
        Task<List<ChatMessageDto>?> GetAllMessageInProjectAsync(int roomId);
    }
}
