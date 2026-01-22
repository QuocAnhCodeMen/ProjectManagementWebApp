using Microsoft.AspNetCore.SignalR;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;

namespace ProjectManage.Api.Hubs
{
    public class GroupChatHub:Hub
    {
        private readonly IChatMessageService _chatMessageService;
        public GroupChatHub(IChatMessageService chatMessageService)
        {
            _chatMessageService = chatMessageService;
        }
        public async Task JoinGroup(string roomId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
            Console.WriteLine("UserConenctID Connect to Room{0}",roomId);
            await Clients.Group(roomId).SendAsync("SystemMessage",
                $"UserID: {Context.ConnectionId} Join Group: {roomId}");
        }

        public async Task leaveGroupAsync(string roomId)
        {
            await Clients.Group(roomId).SendAsync("SystemMessage",
                $"UserID: {Context.ConnectionId} leave Group: {roomId}");

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);

        }
        public async Task SendMessage(string roomId,string senderId, string message)
        {
            var chatMessageDto = new ChatMessageDto() { 
                RoomId = Convert.ToInt32(roomId),
                SenderId = Convert.ToInt32(senderId),
                Message = message,
                CreatedAt = DateTime.Now,
            
            };
            await _chatMessageService.CreateChatMessageAsync(chatMessageDto);
            await Clients.Group(roomId).SendAsync("UserMessage", message);
        }
    }
}
