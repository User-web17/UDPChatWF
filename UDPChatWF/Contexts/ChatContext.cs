using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using UDPChatWF.Entities;

namespace UDPChatWF.Contexts
{
    public class ChatContext : DbContext
    {
        public DbSet<ChatMessage> Messages { get; set; }

        public ChatContext()
        {

        }

        protected override void OnConfiguring(
            DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=chat.db");
        }
    }
}
