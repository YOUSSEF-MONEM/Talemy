// Hubs/ChatHub.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Talemy.Application.DTOs.Chat;
using Talemy.Application.InterfacesServices;
using Talemy.Application.Services;
using Talemy.Core.Enums;

namespace Talemy.API.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;
        private readonly AdminConnectionTracker _tracker;

        public ChatHub(IChatService chatService, AdminConnectionTracker tracker)
        {
            _chatService = chatService;
            _tracker = tracker;
        }

        // ══════════════════════════════════════════════════
        //  لما أي User يتصل — نشوف لو Admin نضيفه للـ Tracker
        // ══════════════════════════════════════════════════
        public override async Task OnConnectedAsync()
        {
            var userId = GetCurrentUserId();
            var roles = Context.User?
                .FindAll(ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList() ?? [];

            if (roles.Contains("Admin"))
            {
                await _tracker.AdminConnectedAsync(userId);

                // إبلاغ كل الـ Admins إن في أدمن جديد Online
                await Clients.Group("admins")
                    .SendAsync("AdminOnline", userId);

                // الأدمن يدخل في Group خاص بالـ Admins
                await Groups.AddToGroupAsync(Context.ConnectionId, "admins");
            }

            await base.OnConnectedAsync();
        }

        // ══════════════════════════════════════════════════
        //  لما الـ User ينقطع
        // ══════════════════════════════════════════════════
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetCurrentUserId();
            var roles = Context.User?
                .FindAll(ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList() ?? [];

            if (roles.Contains("Admin"))
            {
                await _tracker.AdminDisconnectedAsync(userId);

                // إبلاغ كل الـ Admins إن الأدمن ده Offline
                await Clients.Group("admins")
                    .SendAsync("AdminOffline", userId);
            }

            await base.OnDisconnectedAsync(exception);
        }

        // ══════════════════════════════════════════════════
        //  User يدخل المحادثة
        // ══════════════════════════════════════════════════
        public async Task JoinConversation(int conversationId)
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                ConversationGroup(conversationId));

            await _chatService.MarkAsReadAsync(
                conversationId, GetCurrentUserId());
        }

        // ══════════════════════════════════════════════════
        //  User يخرج من المحادثة
        // ══════════════════════════════════════════════════
        public async Task LeaveConversation(int conversationId)
        {
            await Groups.RemoveFromGroupAsync(
                Context.ConnectionId,
                ConversationGroup(conversationId));
        }

        // ══════════════════════════════════════════════════
        //  إرسال رسالة
        // ══════════════════════════════════════════════════
        public async Task SendMessage(int conversationId, string content)
        {
            var senderId = GetCurrentUserId();
            var dto = new SendMessageDto { Content = content };

            var message = await _chatService
                .SendMessageAsync(conversationId, senderId, dto);

            // بعت الرسالة لكل المتصلين في الـ Group
            await Clients
                .Group(ConversationGroup(conversationId))
                .SendAsync("ReceiveMessage", message);
        }

        // ══════════════════════════════════════════════════
        //  تعليم رسائل كمقروءة
        // ══════════════════════════════════════════════════
        public async Task MarkAsRead(int conversationId)
        {
            var readerId = GetCurrentUserId();
            await _chatService.MarkAsReadAsync(conversationId, readerId);

            await Clients
                .Group(ConversationGroup(conversationId))
                .SendAsync("MessagesRead", new { conversationId, readerId });
        }

        // ══════════════════════════════════════════════════
        //  Private Helpers
        // ══════════════════════════════════════════════════
        private int GetCurrentUserId()
        {
            var claim = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new HubException("توكن غير صالح");

            if (!int.TryParse(claim, out var userId))
                throw new HubException("توكن غير صالح");

            return userId;
        }

        private static string ConversationGroup(int conversationId) =>
            $"conversation_{conversationId}";
    }
}