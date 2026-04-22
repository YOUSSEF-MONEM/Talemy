// GuardianController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talemy.Application.DTOs.Guardian;
using Talemy.Application.InterfacesServices;

namespace Talemy.API.Controllers
{
    [Route("api/guardian")]
    [ApiController]
    [Authorize(Roles = "Guardian")]
    public class GuardianController : BaseController
    {
        private readonly IGuardianService _guardianService;

        public GuardianController(IGuardianService guardianService)
        {
            _guardianService = guardianService;
        }

        // ══════════════════════════════════════════════════
        //  GET api/guardian/students
        //  جلب كل الطلاب التابعين للـ Guardian
        // ══════════════════════════════════════════════════
        [HttpGet("students")]
        public async Task<IActionResult> GetMyStudents()
        {
            var students = await _guardianService.GetMyStudentsAsync(GetCurrentUserId());
            return Ok(students);
        }

        // ══════════════════════════════════════════════════
        //  GET api/guardian/students/{studentId}
        //  نظرة عامة على طالب — كورساته وتقدمه
        // ══════════════════════════════════════════════════
        [HttpGet("students/{studentId:int}")]
        public async Task<IActionResult> GetStudentOverview(int studentId)
        {
            var overview = await _guardianService
                .GetStudentOverviewAsync(GetCurrentUserId(), studentId);
            return Ok(overview);
        }

        // ══════════════════════════════════════════════════
        //  GET api/guardian/students/{studentId}/courses/{courseId}
        //  تفاصيل تقدم طالب في كورس معين
        // ══════════════════════════════════════════════════
        [HttpGet("students/{studentId:int}/courses/{courseId:int}")]
        public async Task<IActionResult> GetStudentCourseProgress(
            int studentId, int courseId)
        {
            var progress = await _guardianService
                .GetStudentCourseProgressAsync(GetCurrentUserId(), studentId, courseId);
            return Ok(progress);
        }
    }
}