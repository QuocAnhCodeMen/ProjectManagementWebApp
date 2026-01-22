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
    public class ChatRoomService : IChatRoomService
    {
        private readonly IChatRoomRepository _chatRoomRepository;
        private readonly IMapper _mapper;
        public ChatRoomService(IChatRoomRepository chatRoomRepository, IMapper mapper)
        {
            
            _mapper = mapper;
            _chatRoomRepository = chatRoomRepository;
        }

        public async Task<bool> CreateChatRoomAsync(ChatRoomCreateDto chatRoomDto)
        {
            var chatRoom = _mapper.Map<ChatRoom>(chatRoomDto);
            var resCreate = await _chatRoomRepository.CreateChatRoomAsync(chatRoom);
            if(resCreate is false) { return false; }
            var resDatabase = await _chatRoomRepository.SaveChangesAsync();
            if(resDatabase is -1) { return false; }
            return true;

        }

        public async Task<bool> DeleteChatRoomAsync(int roomId)
        {
            var resDelete = await _chatRoomRepository.DeleteChatRoomAsync(roomId);
            if (resDelete is false) { return false; }
            var resDatabase = await _chatRoomRepository.SaveChangesAsync();
            if(resDatabase is -1) { return false; }
            return true;
        }

        public async Task<List<ChatRoomlistDto>> GetAllChatRooms()
        {
            var chatRooms = await _chatRoomRepository.GetAllChatRoomAsync();
            var chatRoomDtos = _mapper.Map<List<ChatRoomlistDto>>(chatRooms);
            return chatRoomDtos;
        }

        public async Task<List<ChatRoomlistDto>?> GetAllChatRoomsInProject(int projectId)
        {
            var chatRoomsInProject = await _chatRoomRepository.GetAllChatRoomsInProjectAsync(projectId);
            if(chatRoomsInProject is null) { return null; }
            var dtos = _mapper.Map<List<ChatRoomlistDto>>(chatRoomsInProject);
            return dtos;
        }

        public async Task<int> GetRoomIdFromProject(int projectId)
        {
           return await _chatRoomRepository.GetRoomIdFromProject(projectId);
        }

        public async Task<bool> UpdateChatRoomAsync(int roomId, ChatRoomUpdateDto chatRoomUpdateDto)
        {
            var chatRoomNewValue = _mapper.Map<ChatRoom>(chatRoomUpdateDto);
            var resUpdate = await _chatRoomRepository.UpdateChatRoomAsync(roomId, chatRoomNewValue);
            if(resUpdate is false) { return false; }
            var resDatabase = await _chatRoomRepository.SaveChangesAsync();
            if(resDatabase is -1) { return false; }
            return true;
        }
    }
}
