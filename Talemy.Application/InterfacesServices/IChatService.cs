// IChatService.cs
using Talemy.Application.DTOs.Chat;

namespace Talemy.Application.InterfacesServices
{
    public interface IChatService
    {
        /// <summary>فتح أو جلب محادثة الـ User مع الأدمن</summary>
        Task<ConversationDto> GetOrCreateConversationAsync(int userId);

        /// <summary>جلب تفاصيل المحادثة مع الرسائل</summary>
        Task<ConversationDetailsDto> GetConversationAsync(int conversationId, int requesterId);

        /// <summary>إرسال رسالة</summary>
        Task<MessageDto> SendMessageAsync(int conversationId, int senderId, SendMessageDto dto);

        /// <summary>تعليم الرسائل كمقروءة</summary>
        Task MarkAsReadAsync(int conversationId, int readerId);

        /// <summary>جلب كل المحادثات — للأدمن</summary>
        Task<IReadOnlyList<ConversationDto>> GetAllConversationsAsync(
            int adminId, int page = 1, int pageSize = 20);

        /// <summary>إغلاق محادثة — للأدمن</summary>
        Task CloseConversationAsync(int conversationId, int adminId);

        /// <summary>إعادة فتح محادثة — للأدمن</summary>
        Task ReopenConversationAsync(int conversationId, int adminId);
    }
}