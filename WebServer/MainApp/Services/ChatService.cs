using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.SignalR.Client;
using System.Security.Claims;

namespace WebServer.MainApp.Services
{
    public class ChatService : IAsyncDisposable
    {
        private HubConnection? _connection;
        public event Action<string>? SystemMessageHandler;
        public event Action<string>? UserMessageHandler;
  
      
        public async Task Connnect()
        {
            _connection = new HubConnectionBuilder()
                                    .WithUrl("http://localhost:5036/chat")
                                    .WithAutomaticReconnect()
                                    .Build();
            _connection.On<string>("SystemMessage", async (message) =>
            {
                SystemMessageHandler?.Invoke(message);
            });
            _connection.On<string>("UserMessage", async (message) =>
            {
                UserMessageHandler?.Invoke(message);
            });
            await _connection.StartAsync();
        }



        public async Task EnsuareConnected()
        {
            if (_connection is null)
            {
                await Connnect();
            }
        }
        public async Task JoinGroup(string groupName)
        {
            await EnsuareConnected();
            await _connection!.InvokeAsync("JoinGroup", groupName);

        }
        public async Task LeaveGroupAsyn(string groupName)
        {
            await EnsuareConnected();
            await _connection!.InvokeAsync("leaveGroupAsync", groupName);
        }
        public async Task SendMessage(string groupName,string senderId,string message)
        {
            await EnsuareConnected();
            await _connection!.InvokeAsync("SendMessage", groupName, senderId, message);
        }

        async ValueTask IAsyncDisposable.DisposeAsync()
        {
            if (_connection is not null)
            {
                await _connection.DisposeAsync();
            }
        }
    }
}
