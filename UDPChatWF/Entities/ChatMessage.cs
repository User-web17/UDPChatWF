using System;
using System.Collections.Generic;
using System.Text;

namespace UDPChatWF.Entities
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public string Username { get; set; } = "";

        public string Message { get; set; } = "";

        public DateTime SentAt { get; set; }

        public string Color { get; set; } = "";
    }
}
