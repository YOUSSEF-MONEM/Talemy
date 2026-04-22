// IConversationRepository.cs
using Talemy.Core.Entities;

namespace Talemy.Core.IRepositories
{
    public interface IConversationRepository : IBaseRepository<Conversation>
    {
        /// <summary>جلب محادثة بين User وAdmin معينين</summary>
        Task<Conversation?> GetByUserAndAdminAsync(int userId, int adminId);

        /// <summary>جلب محادثة مع الرسائل</summary>
        Task<Conversation?> GetWithMessagesAsync(int conversationId);

        /// <summary>جلب كل محادثات الأدمن مع آخر رسالة</summary>
        Task<IReadOnlyList<Conversation>> GetAdminConversationsAsync(
            int adminId, int page = 1, int pageSize = 20);

        /// <summary>جلب محادثة الـ User مع آخر رسالة</summary>
        Task<Conversation?> GetUserConversationAsync(int userId);

        /// <summary>التحقق من وجود محادثة بين User وAdmin</summary>
        Task<bool> ExistsAsync(int userId, int adminId);

        /// <summary>جلب عدد المحادثات النشطة لأدمن معين</summary>
        Task<int> GetActiveConversationsCountAsync(int adminId);
    }
}