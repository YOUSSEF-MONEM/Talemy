// ConversationRepository.cs
using Microsoft.EntityFrameworkCore;
using Talemy.Core.Entities;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class ConversationRepository : BaseRepository<Conversation>, IConversationRepository
    {
        public ConversationRepository(TalemyDbContext context) : base(context) { }

        /// <summary>جلب محادثة بين User وAdmin معينين</summary>
        public async Task<Conversation?> GetByUserAndAdminAsync(int userId, int adminId)
        {
            return await _context.Conversations
                .Include(c => c.User)
                .Include(c => c.Admin)
                .FirstOrDefaultAsync(c => c.UserId == userId
                                       && c.AdminId == adminId);
        }

        /// <summary>جلب محادثة مع الرسائل</summary>
        public async Task<Conversation?> GetWithMessagesAsync(int conversationId)
        {
            return await _context.Conversations
                .Include(c => c.User)
                .Include(c => c.Admin)
                .Include(c => c.Messages.OrderBy(m => m.SentAt))
                    .ThenInclude(m => m.Sender)
                .FirstOrDefaultAsync(c => c.Id == conversationId);
        }

        /// <summary>جلب كل محادثات الأدمن مع آخر رسالة</summary>
        public async Task<IReadOnlyList<Conversation>> GetAdminConversationsAsync(
            int adminId, int page = 1, int pageSize = 20)
        {
            return await _context.Conversations
                .AsNoTracking()
                .Include(c => c.User)
                .Include(c => c.Messages
                    .OrderByDescending(m => m.SentAt)
                    .Take(1))
                .Where(c => c.AdminId == adminId)
                .OrderByDescending(c => c.LastMessageAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>جلب محادثة الـ User</summary>
        public async Task<Conversation?> GetUserConversationAsync(int userId)
        {
            return await _context.Conversations
                .AsNoTracking()
                .Include(c => c.Admin)
                .Include(c => c.Messages
                    .OrderByDescending(m => m.SentAt)
                    .Take(1))
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        /// <summary>التحقق من وجود محادثة</summary>
        public async Task<bool> ExistsAsync(int userId, int adminId)
        {
            return await _context.Conversations
                .AnyAsync(c => c.UserId == userId
                            && c.AdminId == adminId);
        }

        /// <summary>جلب عدد المحادثات النشطة لأدمن معين</summary>
        public async Task<int> GetActiveConversationsCountAsync(int adminId)
        {
            return await _context.Conversations
                .CountAsync(c => c.AdminId == adminId
                              && !c.IsClosedByAdmin);
        }

    }
}