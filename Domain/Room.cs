using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Room : Chat.Chat
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public Guid CreatorId { get; set; }

        public virtual User Creator { get; set; }
        public virtual ICollection<User> Users { get; set; } = new List<User>();

        public Room(string name, User creator) : base()
        {
            Name = name;
            CreatorId = creator.Id;
            Creator = creator;
            Users.Add(creator);
        }

        private Room() { }

       
    }
}
