// IMessageRepository.cs
using Talemy.Core.Entities;

namespace Talemy.Core.IRepositories
{
    public interface IMessageRepository : IBaseRepository<Message>
    {
        /// <summary>جلب رسائل محادثة معينة مع pagination</summary>
        Task<IReadOnlyList<Message>> GetByConversationAsync(
            int conversationId, int page = 1, int pageSize = 50);

        /// <summary>عدد الرسائل الغير مقروءة للـ User</summary>
        Task<int> GetUnreadCountAsync(int conversationId, int userId);

        /// <summary>تعليم كل رسائل المحادثة كمقروءة</summary>
        Task MarkAllAsReadAsync(int conversationId, int readerId);
    }
}