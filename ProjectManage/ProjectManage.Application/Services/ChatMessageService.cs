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
    public class ChatMessageService : IChatMessageService
    {
        private readonly IChatMessageRepository _chatMessageRepository;
        private readonly IMapper _mapper;
        public ChatMessageService(IChatMessageRepository chatMessageRepository,
            IMapper mapper)
        {
            _chatMessageRepository = chatMessageRepository;
            _mapper = mapper;
                
        }

        public async Task<bool> CreateChatMessageAsync(ChatMessageDto chatMessageDto)
        {
            var chatMessage = _mapper.Map<ChatMessage>(chatMessageDto);
            var res = await _chatMessageRepository.CreateChatMessageAsync(chatMessage);
            return res;
        }

        public async Task<List<ChatMessageDto>?> GetAllMessageInProjectAsync(int roomId)
        {
            var messages = await _chatMessageRepository.GetAllMessageInProjectAsync(roomId);
            if(messages is null) { return null; }
            var messagesDto = _mapper.Map<List<ChatMessageDto>>(messages);
            return messagesDto;
        }
    }
}
