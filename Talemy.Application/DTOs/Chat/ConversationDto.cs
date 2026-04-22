using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Chat
{
    public class ConversationDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserImage { get; set; }
        public bool IsClosedByAdmin { get; set; }
        public string? LastMessage { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public int UnreadCount { get; set; }
    }
}
