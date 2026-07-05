

///Client 1
using Domain;
using Microsoft.AspNetCore.SignalR.Client;
using System.Data.Common;
using System.Timers;

string username = "Client-1";

string room = "General";

 HubConnection connection = new HubConnectionBuilder().WithUrl($"http://localhost:5124/chat?username={username}").WithAutomaticReconnect().Build();


///Это короче подписки на события ты итак знаешь ( 
connection.On<string>("SystemMessage", message => {
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"System: {message}");
    Console.ResetColor();
});

connection.On<string, string, DateTime>("ReceiveMessage", (username, message, datetime) => {
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"[{datetime:HH:mm}] {username}: {message}");
    Console.ResetColor();
});
connection.On<string, string, DateTime>("ReceivePrivateMessage", (user, message, time) =>
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine($"💌 [Приватно от {user} в {time:HH:mm}]: {message}");
    Console.ResetColor();
});
connection.On<string>("UserConnected", (username) =>
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"✅ {username} подключился");
    Console.ResetColor();
});
connection.On<string>("UserDisconnected", (username) =>
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"❌ {username} отключился");
    Console.ResetColor();
});
connection.On<List<string>>("OnlineUsers", (users) =>
{
    Console.ForegroundColor = ConsoleColor.Gray;
    Console.WriteLine($"🟢 Онлайн ({users.Count}): {string.Join(", ", users)}");
    Console.ResetColor();
});

try
{
    await connection.StartAsync();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"✅ Подключено как {username}");
    Console.ResetColor();

    await connection.InvokeAsync("GetOnlineUsers");


}catch(Exception ex)
{
    Console.WriteLine($"❌ Ошибка подключения: {ex.Message}");
    Console.ReadKey();
    Environment.Exit(1);
}


    Console.WriteLine("\n📝 Команды:");
    Console.WriteLine("  /join [комната]  - присоединиться к комнате");
    Console.WriteLine("  /users           - показать онлайн пользователей");
    Console.WriteLine("  /pm [пользователь] [сообщение] - приватное сообщение");
    Console.WriteLine("  /help            - показать справку");
    Console.WriteLine("  /exit            - выйти");
Console.WriteLine("  /room [группа] [сообщение] - сообщение в комнату");
Console.WriteLine("----------------------------------------\n");

    while (true)
    {
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) continue;

        if (input.StartsWith("/"))
        {
            await HandleCommand(input);
        }
        else
        {
        //забей
            await connection.InvokeAsync("SendMessage", room, input);
        }
    }


 async Task HandleCommand(string command)
{
    var parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var cmd = parts[0].ToLower();

    switch (cmd)
    {
        case "/join":
            if (parts.Length > 1)
            {
                room = parts[1];
                await connection.InvokeAsync("JoinRoom", room);
            }
            else
            {
                Console.WriteLine("Укажите имя комнаты: /join [комната]");
            }
            break;

        case "/users":
            await connection.InvokeAsync("GetOnlineUsers");
            break;

        case "/pm":
            if (parts.Length >= 3)
            {
                var targetUser = parts[1];
                var pmessage = string.Join(" ", parts.Skip(2));
                await connection.InvokeAsync("SendPrivateMessage", targetUser, pmessage);
            }
            else
            {
                Console.WriteLine("Формат: /pm [пользователь] [сообщение]");
            }
            break;

        case "/help":
            Console.WriteLine("📚 Доступные команды:");
            Console.WriteLine("  /join [комната]  - присоединиться к комнате");
            Console.WriteLine("  /users           - показать онлайн пользователей");
            Console.WriteLine("  /pm [пользователь] [сообщение] - приватное сообщение");
            Console.WriteLine("  /exit            - выйти");
            Console.WriteLine("  /room [группа] [сообщение] - сообщение в комнату");
            break;

        case "/exit":
            await connection.DisposeAsync();
            Environment.Exit(0);
            break;
        case "/room":
            var message = string.Join(" ", parts.Skip(2));
            var Group = string.Join(" ", parts[1]);

            Console.WriteLine($"Group : {Group}, message: {message}");
            await connection.InvokeAsync("SendMessageRoom", Group, message);
            break;
        default:
            Console.WriteLine($"Неизвестная команда: {cmd}. Введите /help для справки");
            break;
    }
}
