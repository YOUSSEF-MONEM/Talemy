// MessageRepository.cs
using Microsoft.EntityFrameworkCore;
using Talemy.Core.Entities;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class MessageRepository : BaseRepository<Message>, IMessageRepository
    {
        public MessageRepository(TalemyDbContext context) : base(context) { }

        /// <summary>جلب رسائل محادثة مع pagination</summary>
        public async Task<IReadOnlyList<Message>> GetByConversationAsync(
            int conversationId, int page = 1, int pageSize = 50)
        {
            return await _context.Messages
                .AsNoTracking()
                .Include(m => m.Sender)
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.SentAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>عدد الرسائل الغير مقروءة</summary>
        public async Task<int> GetUnreadCountAsync(int conversationId, int userId)
        {
            return await _context.Messages
                .CountAsync(m => m.ConversationId == conversationId
                              && m.SenderId != userId
                              && !m.IsRead);
        }

        /// <summary>تعليم كل الرسائل كمقروءة</summary>
        public async Task MarkAllAsReadAsync(int conversationId, int readerId)
        {
            await _context.Messages
                .Where(m => m.ConversationId == conversationId
                         && m.SenderId != readerId
                         && !m.IsRead)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(m => m.IsRead, true)
                    .SetProperty(m => m.ReadAt, DateTime.UtcNow));
        }
    }
}