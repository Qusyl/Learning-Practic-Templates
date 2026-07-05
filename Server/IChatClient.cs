
using Domain;
using Domain.Chat;

namespace ClientApi
{
    public interface IChatClient
    {
        Task ClientJoinedToRoom(Room room, User user);

        Task ClientLeftRoom(Room room, User user);

        Task RoomMessageRecieved(Room room, Message message);

        Task PrivateMessageReceived(PrivateChat chat, Message message);
    }
}
