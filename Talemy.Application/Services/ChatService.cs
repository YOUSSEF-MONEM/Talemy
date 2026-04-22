// ChatService.cs
using Talemy.Application.DTOs.Chat;
using Talemy.Application.InterfacesServices;
using Talemy.Core;
using Talemy.Core.Entities;
using Talemy.Core.Enums;
using Talemy.Core.Exceptions;

namespace Talemy.Application.Services
{
    public class ChatService(
        IUnitOfWork _uow,
        AdminConnectionTracker _tracker) : IChatService
    {
        /// <summary>فتح أو جلب محادثة الـ User مع أفضل أدمن متاح</summary>
        public async Task<ConversationDto> GetOrCreateConversationAsync(int userId)
        {
            // أولاً نشوف لو في محادثة موجودة
            var existing = await _uow.Conversations.GetUserConversationAsync(userId);
            if (existing is not null)
                return await MapToConversationDtoAsync(existing, userId);

            // نحاول نجيب أدمن Online أولاً
            var adminId = await GetBestAdminAsync();

            var conversation = Conversation.Create(userId, adminId);
            await _uow.Conversations.AddAsync(conversation);
            await _uow.SaveChangesAsync();

            // زيادة حمل الأدمن ده
            await _tracker.IncrementLoadAsync(adminId);

            return await MapToConversationDtoAsync(conversation, userId);
        }

        // ══ باقي الـ Methods زي ما هي ══════════════════════

        public async Task<ConversationDetailsDto> GetConversationAsync(
            int conversationId, int requesterId)
        {
            var conversation = await _uow.Conversations
                .GetWithMessagesAsync(conversationId)
                ?? throw new NotFoundException("Conversation", conversationId);

            if (conversation.UserId != requesterId &&
                conversation.AdminId != requesterId)
                throw new ForbiddenException("ليس لديك صلاحية الوصول لهذه المحادثة");

            return new ConversationDetailsDto
            {
                Id = conversation.Id,
                UserId = conversation.UserId,
                UserName = conversation.User.FullName,
                IsClosedByAdmin = conversation.IsClosedByAdmin,
                Messages = conversation.Messages
                    .Select(MapToMessageDto).ToList()
            };
        }

        public async Task<MessageDto> SendMessageAsync(
            int conversationId, int senderId, SendMessageDto dto)
        {
            var conversation = await _uow.Conversations.GetByIdAsync(conversationId)
                ?? throw new NotFoundException("Conversation", conversationId);

            if (conversation.UserId != senderId &&
                conversation.AdminId != senderId)
                throw new ForbiddenException("ليس لديك صلاحية الإرسال في هذه المحادثة");

            if (conversation.IsClosedByAdmin)
                throw new BadRequestException("المحادثة مغلقة");

            var message = Message.Create(conversationId, senderId, dto.Content);
            await _uow.Messages.AddAsync(message);

            conversation.UpdateLastMessageAt();
            await _uow.SaveChangesAsync();

            return MapToMessageDto(message);
        }

        public async Task MarkAsReadAsync(int conversationId, int readerId)
        {
            var conversation = await _uow.Conversations.GetByIdAsync(conversationId)
                ?? throw new NotFoundException("Conversation", conversationId);

            if (conversation.UserId != readerId &&
                conversation.AdminId != readerId)
                throw new ForbiddenException("ليس لديك صلاحية");

            await _uow.Messages.MarkAllAsReadAsync(conversationId, readerId);
            await _uow.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<ConversationDto>> GetAllConversationsAsync(
            int adminId, int page = 1, int pageSize = 20)
        {
            var conversations = await _uow.Conversations
                .GetAdminConversationsAsync(adminId, page, pageSize);

            var result = new List<ConversationDto>();
            foreach (var c in conversations)
                result.Add(await MapToConversationDtoAsync(c, adminId));

            return result;
        }

        public async Task CloseConversationAsync(int conversationId, int adminId)
        {
            var conversation = await _uow.Conversations.GetByIdAsync(conversationId)
                ?? throw new NotFoundException("Conversation", conversationId);

            if (conversation.AdminId != adminId)
                throw new ForbiddenException("ليس لديك صلاحية إغلاق هذه المحادثة");

            conversation.CloseByAdmin();
            await _uow.SaveChangesAsync();

            // تقليل حمل الأدمن لما يغلق المحادثة
            await _tracker.DecrementLoadAsync(adminId);
        }

        public async Task ReopenConversationAsync(int conversationId, int adminId)
        {
            var conversation = await _uow.Conversations.GetByIdAsync(conversationId)
                ?? throw new NotFoundException("Conversation", conversationId);

            if (conversation.AdminId != adminId)
                throw new ForbiddenException("ليس لديك صلاحية فتح هذه المحادثة");

            conversation.Reopen();
            await _uow.SaveChangesAsync();

            // زيادة الحمل تاني لما المحادثة تتفتح
            await _tracker.IncrementLoadAsync(adminId);
        }

        // ══ Private Helpers ════════════════════════════════

        /// <summary>
        /// جلب أفضل أدمن متاح:
        /// ١ — لو في أدمن Online → اجيب الأقل تحميلاً
        /// ٢ — لو مفيش Online → اجيب الأقل محادثات في الـ DB
        /// </summary>
        private async Task<int> GetBestAdminAsync()
        {
            // محاولة ١ — أدمن Online والأقل تحميلاً
            var onlineAdminId = await _tracker.GetLeastLoadedAdminAsync();
            if (onlineAdminId.HasValue)
                return onlineAdminId.Value;

            // محاولة ٢ — لو مفيش أدمن Online، نجيب من الـ DB
            // نجيب كل الـ Admins ونشوف مين أقل محادثات
            var allUsers = await _uow.Users.GetAllAsync();
            var admins = allUsers
                .Where(u => u.MyRoles.Any(r => r.Role == Roles.Admin))
                .ToList();

            if (!admins.Any())
                throw new NotFoundException("لا يوجد أدمن في النظام");

            // نجيب عدد المحادثات لكل أدمن من الـ DB
            var adminLoads = new List<(int AdminId, int Load)>();
            foreach (var admin in admins)
            {
                var count = await _uow.Conversations
                    .GetActiveConversationsCountAsync(admin.Id);
                adminLoads.Add((admin.Id, count));
            }

            // نرجع الأقل تحميلاً
            return adminLoads.OrderBy(x => x.Load).First().AdminId;
        }

        // ══ Mappers ════════════════════════════════════════

        private async Task<ConversationDto> MapToConversationDtoAsync(
            Conversation c, int requesterId)
        {
            var unread = await _uow.Messages
                .GetUnreadCountAsync(c.Id, requesterId);
            var lastMessage = c.Messages
                .OrderByDescending(m => m.SentAt)
                .FirstOrDefault();

            return new ConversationDto
            {
                Id = c.Id,
                UserId = c.UserId,
                UserName = c.User?.FullName ?? string.Empty,
                UserImage = c.User?.ProfileImageUrl,
                IsClosedByAdmin = c.IsClosedByAdmin,
                LastMessage = lastMessage?.Content,
                LastMessageAt = c.LastMessageAt,
                UnreadCount = unread
            };
        }

        private static MessageDto MapToMessageDto(Message m) => new()
        {
            Id = m.Id,
            SenderId = m.SenderId,
            SenderName = m.Sender?.FullName ?? string.Empty,
            Content = m.Content,
            IsRead = m.IsRead,
            SentAt = m.SentAt,
            ReadAt = m.ReadAt
        };
    }
}