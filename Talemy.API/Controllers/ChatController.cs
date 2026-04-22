// ChatController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talemy.Application.DTOs.Chat;
using Talemy.Application.InterfacesServices;

namespace Talemy.API.Controllers
{
    [Route("api/chat")]
    [ApiController]
    [Authorize]
    public class ChatController : BaseController
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        // ══════════════════════════════════════════════════
        //  GET api/chat/my-conversation
        //  جلب أو إنشاء محادثة الـ User
        // ══════════════════════════════════════════════════
        [HttpGet("my-conversation")]
        [Authorize(Roles = "Student,Teacher,Guardian")]
        public async Task<IActionResult> GetOrCreateConversation()
        {
            var result = await _chatService
                .GetOrCreateConversationAsync(GetCurrentUserId());
            return Ok(result);
        }

        // ══════════════════════════════════════════════════
        //  GET api/chat/conversations/{id}
        //  جلب تفاصيل المحادثة مع الرسائل
        // ══════════════════════════════════════════════════
        [HttpGet("conversations/{id:int}")]
        public async Task<IActionResult> GetConversation(int id)
        {
            var result = await _chatService
                .GetConversationAsync(id, GetCurrentUserId());
            return Ok(result);
        }

        // ══════════════════════════════════════════════════
        //  GET api/chat/conversations — للأدمن
        //  جلب كل المحادثات
        // ══════════════════════════════════════════════════
        [HttpGet("conversations")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllConversations(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _chatService
                .GetAllConversationsAsync(GetCurrentUserId(), page, pageSize);
            return Ok(result);
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/chat/conversations/{id}/close — للأدمن
        // ══════════════════════════════════════════════════
        [HttpPatch("conversations/{id:int}/close")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CloseConversation(int id)
        {
            await _chatService.CloseConversationAsync(id, GetCurrentUserId());
            return Ok(new { message = "تم إغلاق المحادثة" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/chat/conversations/{id}/reopen — للأدمن
        // ══════════════════════════════════════════════════
        [HttpPatch("conversations/{id:int}/reopen")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ReopenConversation(int id)
        {
            await _chatService.ReopenConversationAsync(id, GetCurrentUserId());
            return Ok(new { message = "تم إعادة فتح المحادثة" });
        }
    }
}