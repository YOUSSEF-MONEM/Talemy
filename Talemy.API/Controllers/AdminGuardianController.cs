// AdminGuardianController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talemy.Application.DTOs.Guardian;
using Talemy.Application.InterfacesServices;

namespace Talemy.API.Controllers
{
    [Route("api/admin/guardians")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminGuardianController : BaseController
    {
        private readonly IGuardianService _guardianService;

        public AdminGuardianController(IGuardianService guardianService)
        {
            _guardianService = guardianService;
        }

        // ══════════════════════════════════════════════════
        //  POST api/admin/guardians/{guardianId}/students
        //  إضافة طالب للـ Guardian
        // ══════════════════════════════════════════════════
        [HttpPost("{guardianId:int}/students")]
        public async Task<IActionResult> AddStudent(
            int guardianId, [FromBody] AddStudentToGuardianDto dto)
        {
            await _guardianService.AddStudentAsync(guardianId, dto);
            return Ok(new { message = "تم إضافة الطالب للواصي بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  DELETE api/admin/guardians/{guardianId}/students/{studentId}
        //  إزالة طالب من الـ Guardian
        // ══════════════════════════════════════════════════
        [HttpDelete("{guardianId:int}/students/{studentId:int}")]
        public async Task<IActionResult> RemoveStudent(int guardianId, int studentId)
        {
            await _guardianService.RemoveStudentAsync(guardianId, studentId);
            return Ok(new { message = "تم إزالة الطالب من الواصي بنجاح" });
        }
    }
}