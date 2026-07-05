using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Chat
{
    public class PrivateChat : Chat
    {
        public Guid User1Id { get; set; }
        public Guid User2Id { get; set; }

        public virtual User User1 { get; set; }
        public virtual User User2 { get; set; }

        public PrivateChat(User user1, User user2) : base()
        {
            User1Id = user1.Id;
            User2Id = user2.Id;
            User1 = user1;
            User2 = user2;
        }

        private PrivateChat() { }
    }
}
