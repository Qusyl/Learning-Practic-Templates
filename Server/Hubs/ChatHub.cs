using Application.Dto;
using ClientApi;
using Domain;
using Domain.Chat;
using Infrastructure.Persistance.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace ServerApi.Hubs
{

    public class ChatHub : Hub
    {

        private static readonly ConcurrentDictionary<string, string> _users = new();
        private static readonly ConcurrentDictionary<string, HashSet<string>> _rooms = new();


        public override async Task OnConnectedAsync()
        {
            var username = Context.GetHttpContext()?.Request.Query["Username"];

            if (!string.IsNullOrEmpty(username))
            {
                _users[Context.ConnectionId] = username!;

                await Clients.All.SendAsync("UserConnected", username);

                await Clients.Caller.SendAsync($"SystemMessage", $"Добро пожаловать, {username}");

            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (_users.TryRemove(Context.ConnectionId, out var username))
            {
                await Clients.All.SendAsync("UserDisconnected", username);

            }
            await base.OnDisconnectedAsync(exception);
        }

        public async Task JoinRoom(string roomName)
        {
            var username = _users.GetValueOrDefault(Context.ConnectionId, "Unknown");

            foreach (var room in _rooms.Keys)
            {

                await Groups.RemoveFromGroupAsync(Context.ConnectionId, room);
                if (_rooms.TryGetValue(room, out var users))
                {
                    users.Remove(Context.ConnectionId);
                }
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
            _rooms.AddOrUpdate(roomName,
                new HashSet<string> { Context.ConnectionId },
                (key, existing) => { existing.Add(Context.ConnectionId); return existing; });

            await Clients.Group(roomName).SendAsync("SystemMessage", $"{username} присоединился к комнате {roomName}");
            await Clients.Caller.SendAsync("SystemMessage", $"Вы присоединились к комнате {roomName}");


        }

        public async Task SendMessageRoom(string message, string roomName ) {
            var username = _users.GetValueOrDefault(Context.ConnectionId, "Unknown");


            if(_rooms.TryGetValue(roomName, out var users))
            {
                if (users.Contains(Context.ConnectionId))
                {
                    await Clients.Group(roomName).SendAsync("ReceiveMessage", username, message, DateTime.UtcNow);
                }
            }
        }

        public async Task SendPrivateMessage(string targetUsername, string message)
        {
            var username = _users.GetValueOrDefault(Context.ConnectionId, "Unknown");

            var targetConnection = _users.FirstOrDefault(u => u.Value == targetUsername).Key;

            if (targetConnection != null) {
                await Clients.Client(targetConnection).SendAsync("ReceivePrivateMessage", username, message, DateTime.UtcNow);
                await Clients.Caller.SendAsync("ReceivePrivateMessage", username, message, DateTime.UtcNow);
            }
            else
            {
                await Clients.Caller.SendAsync("SystemMessage", $"Пользователя с именем {username} не найден!");
            }
        }

        public async Task GetOnlineUsers()
        {
            var users = _users.Values.ToList();

            await Clients.Caller.SendAsync("OnlineUsers", users);
        }
    }
}

