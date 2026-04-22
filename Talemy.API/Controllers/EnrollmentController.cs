// EnrollmentController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talemy.Application.DTOs.Enrollment;
using Talemy.Application.InterfacesServices;

namespace Talemy.API.Controllers
{
    [Route("api/enrollments")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class EnrollmentController : BaseController
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        // ══════════════════════════════════════════════════
        //  GET api/enrollments
        //  جلب كل اشتراكات الطالب
        // ══════════════════════════════════════════════════
        [HttpGet]
        public async Task<IActionResult> GetMyEnrollments()
        {
            var enrollments = await _enrollmentService
                .GetMyEnrollmentsAsync(GetCurrentUserId());
            return Ok(enrollments);
        }

        // ══════════════════════════════════════════════════
        //  GET api/enrollments/{courseId}
        //  تفاصيل اشتراك مع تقدم الفيديوهات
        // ══════════════════════════════════════════════════
        [HttpGet("{courseId:int}")]
        public async Task<IActionResult> GetEnrollmentDetails(int courseId)
        {
            var details = await _enrollmentService
                .GetEnrollmentDetailsAsync(GetCurrentUserId(), courseId);
            return Ok(details);
        }

        // ══════════════════════════════════════════════════
        //  POST api/enrollments/free
        //  اشتراك في كورس مجاني
        // ══════════════════════════════════════════════════
        [HttpPost("free")]
        public async Task<IActionResult> EnrollFree([FromBody] EnrollRequestDto dto)
        {
            var enrollment = await _enrollmentService
                .EnrollFreeAsync(GetCurrentUserId(), dto.CourseId);
            return Ok(enrollment);
        }

        //// ══════════════════════════════════════════════════
        ////  POST api/enrollments/paid
        ////  اشتراك في كورس مدفوع بعد الدفع
        //// ══════════════════════════════════════════════════
        //[HttpPost("paid")]
        //public async Task<IActionResult> EnrollPaid([FromBody] EnrollRequestDto dto)
        //{
        //    var enrollment = await _enrollmentService
        //        .EnrollPaidAsync(GetCurrentUserId(), dto.CourseId);
        //    return Ok(enrollment);
        //}

        // ══════════════════════════════════════════════════
        //  PATCH api/enrollments/{courseId}/videos/{videoId}/complete
        //  تسجيل إتمام مشاهدة فيديو
        // ══════════════════════════════════════════════════
        [HttpPatch("{courseId:int}/videos/{videoId:int}/complete")]
        public async Task<IActionResult> MarkVideoCompleted(int courseId, int videoId)
        {
            await _enrollmentService
                .MarkVideoCompletedAsync(GetCurrentUserId(), courseId, videoId);
            return Ok(new { message = "تم تسجيل إتمام مشاهدة الفيديو" });
        }
    }
}