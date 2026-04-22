// Conversation.cs
using Talemy.Core.EntityInterfacesSupport;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class Conversation : IEntity
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }        // الطالب / المدرس / الواصي
        public int AdminId { get; private set; }       // الأدمن
        public bool IsClosedByAdmin { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? LastMessageAt { get; private set; }

        // Navigation Properties
        public User User { get; private set; } = null!;
        public User Admin { get; private set; } = null!;

        private readonly List<Message> _messages = new();
        public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

        private Conversation() { }

        public static Conversation Create(int userId, int adminId)
        {
            if (userId <= 0)
                throw new DomainException("معرف المستخدم غير صحيح");

            if (adminId <= 0)
                throw new DomainException("معرف الأدمن غير صحيح");

            if (userId == adminId)
                throw new DomainException("لا يمكن فتح محادثة مع نفسك");

            return new Conversation
            {
                UserId = userId,
                AdminId = adminId,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void UpdateLastMessageAt()
        {
            LastMessageAt = DateTime.UtcNow;
        }

        public void CloseByAdmin()
        {
            if (IsClosedByAdmin)
                throw new DomainException("المحادثة مغلقة بالفعل");

            IsClosedByAdmin = true;
        }

        public void Reopen()
        {
            if (!IsClosedByAdmin)
                throw new DomainException("المحادثة مفتوحة بالفعل");

            IsClosedByAdmin = false;
        }
    }
}