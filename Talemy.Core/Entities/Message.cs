// Message.cs
using Talemy.Core.EntityInterfacesSupport;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class Message : IEntity
    {
        public int Id { get; private set; }
        public int ConversationId { get; private set; }
        public int SenderId { get; private set; }
        public string Content { get; private set; } = string.Empty;
        public bool IsRead { get; private set; }
        public DateTime SentAt { get; private set; }
        public DateTime? ReadAt { get; private set; }

        // Navigation Properties
        public Conversation Conversation { get; private set; } = null!;
        public User Sender { get; private set; } = null!;

        private Message() { }

        public static Message Create(int conversationId, int senderId, string content)
        {
            if (conversationId <= 0)
                throw new DomainException("معرف المحادثة غير صحيح");

            if (senderId <= 0)
                throw new DomainException("معرف المرسل غير صحيح");

            if (string.IsNullOrWhiteSpace(content))
                throw new DomainException("محتوى الرسالة مطلوب");

            if (content.Length > 2000)
                throw new DomainException("الرسالة لا تتجاوز 2000 حرف");

            return new Message
            {
                ConversationId = conversationId,
                SenderId = senderId,
                Content = content.Trim(),
                IsRead = false,
                SentAt = DateTime.UtcNow
            };
        }

        public void MarkAsRead()
        {
            if (IsRead) return;
            IsRead = true;
            ReadAt = DateTime.UtcNow;
        }
    }
}