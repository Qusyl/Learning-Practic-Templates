using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Message
    {
        public Guid Id { get; set; }
        public string MessageBody { get; set; }
        public DateTime SendedAt { get; set; }

        public Guid SenderId { get; set; }
        public virtual User Sender { get; set; }

        public Message(string message, User sender)
        {
            Id = Guid.NewGuid();
            MessageBody = message;
            SendedAt = DateTime.UtcNow;
            SenderId = sender.Id;
            Sender = sender;
           
        }

        private Message() { }
    }
}

