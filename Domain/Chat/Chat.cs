using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Chat
{
    public abstract class Chat
    {
        public Guid Id { get; protected set; }
        public DateTime CreatedAt { get; protected set; }
        public ICollection<Message> Messages { get; set; } = new List<Message>();

        protected Chat()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
        }
    }
}
