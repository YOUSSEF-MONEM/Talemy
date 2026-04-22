using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Talemy.Application.DTOs.Users;
using Talemy.Application.InterfacesServices;

namespace Talemy.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }




        // ══════════════════════════════════════════════════
        //  GET api/users/me
        //  صاحب الحساب يجيب بياناته
        // ══════════════════════════════════════════════════
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = GetCurrentUserId();
            var profile = await _userService.GetMyProfile(userId);
            return Ok(profile);
        }

        // ══════════════════════════════════════════════════
        //  GET api/users/{id}
        //  Admin يجيب بيانات أي يوزر
        // ══════════════════════════════════════════════════
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var profile = await _userService.GetUserById(id);
            return Ok(profile);
        }

        // PATCH api/users/{id}/roles/add
        [HttpPatch("{id:int}/roles/add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddRole(int id, [FromBody] ManageRoleDto dto)
        {
            await _userService.AddRoleToUserAsync(id, dto.Role);
            return Ok(new { message = "تم إضافة الصلاحية بنجاح" });
        }

        // PATCH api/users/{id}/roles/remove
        [HttpPatch("{id:int}/roles/remove")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveRole(int id, [FromBody] ManageRoleDto dto)
        {
            await _userService.RemoveRoleFromUserAsync(id, dto.Role);
            return Ok(new { message = "تم إزالة الصلاحية بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PUT api/users/me
        //  تعديل البيانات الشخصية
        // ══════════════════════════════════════════════════
        [HttpPut("me")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var userId = GetCurrentUserId();
            await _userService.UpdateProfile(userId, dto);
            return Ok(new { message = "تم تحديث البيانات بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/users/me/change-password
        //  تغيير كلمة المرور
        // ══════════════════════════════════════════════════
        [HttpPatch("me/change-password")]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userId = GetCurrentUserId();
            await _userService.ChangePassword(userId, dto);
            return Ok(new { message = "تم تغيير كلمة المرور بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  POST api/users/me/profile-image
        //  رفع صورة البروفايل
        // ══════════════════════════════════════════════════
        [HttpPost("me/profile-image")]
        public async Task<IActionResult> UploadProfileImage(IFormFile image)
        {
            if (image is null || image.Length == 0)
                return BadRequest(new { message = "لم يتم اختيار صورة" });

            var userId = GetCurrentUserId();
            var imageUrl = await _userService.UploadProfileImage(userId, image);

            return Ok(new { imageUrl });
        }

        // ══════════════════════════════════════════════════
        //  DELETE api/users/me/profile-image
        //  حذف صورة البروفايل
        // ══════════════════════════════════════════════════
        [HttpDelete("me/profile-image")]
        public async Task<IActionResult> DeleteProfileImage()
        {
            var userId = GetCurrentUserId();
            await _userService.DeleteProfileImage(userId);
            return Ok(new { message = "تم حذف الصورة بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/users/{id}/deactivate   [Admin]
        //  Admin يوقف حساب يوزر
        // ══════════════════════════════════════════════════
        [HttpPatch("{id:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeactivateUser(int id)
        {

            // Admin ما يوقفش نفسه
            if (id == GetCurrentUserId())
                return BadRequest(new { message = "لا يمكنك إيقاف حسابك الخاص" });

            await _userService.DeactivateUser(id, GetCurrentUserId());

            return Ok(new { message = "تم إيقاف الحساب بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/users/{id}/activate   [Admin]
        //  Admin يفعل حساب يوزر
        // ══════════════════════════════════════════════════
        [HttpPatch("{id:int}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActivateUser(int id)
        {
            await _userService.ActivateUser(id, GetCurrentUserId());
            return Ok(new { message = "تم تفعيل الحساب بنجاح" });
        }
    }
}
