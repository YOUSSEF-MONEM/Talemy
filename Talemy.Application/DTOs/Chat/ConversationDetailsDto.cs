using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Chat
{
    public class ConversationDetailsDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public bool IsClosedByAdmin { get; set; }
        public List<MessageDto> Messages { get; set; } = [];
    }
}
