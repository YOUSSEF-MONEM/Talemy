// ProfessionalTracksController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talemy.Application.DTOs.Tracks;
using Talemy.Application.InterfacesServices;

namespace Talemy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessionalTracksController : BaseController
    {
        private readonly IProfessionalTrackService _trackService;

        public ProfessionalTracksController(IProfessionalTrackService trackService)
        {
            _trackService = trackService;
        }

        // ══════════════════════════════════════════════════
        //  GET api/professional-tracks
        //  جلب كل المسارات النشطة
        // ══════════════════════════════════════════════════
        [HttpGet]
        public async Task<IActionResult> GetActiveTracks(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var tracks = await _trackService.GetActiveTracksAsync(page, pageSize);
            return Ok(tracks);
        }

        // ══════════════════════════════════════════════════
        //  GET api/professional-tracks/{id}
        //  جلب تفاصيل مسار مع الكورسات
        // ══════════════════════════════════════════════════
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTrack(int id)
        {
            var track = await _trackService.GetTrackDetailsAsync(id);
            return Ok(track);
        }

        // ══════════════════════════════════════════════════
        //  POST api/professional-tracks
        //  إنشاء مسار جديد — للأدمن
        // ══════════════════════════════════════════════════
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTrack([FromBody] CreateProfessionalTrackDto dto)
        {
            var track = await _trackService.CreateTrackAsync(dto);
            return CreatedAtAction(nameof(GetTrack), new { id = track.Id }, track);
        }

        // ══════════════════════════════════════════════════
        //  PUT api/professional-tracks/{id}
        //  تعديل مسار — للأدمن
        // ══════════════════════════════════════════════════
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTrack(int id, [FromBody] UpdateProfessionalTrackDto dto)
        {
            await _trackService.UpdateTrackAsync(id, dto);
            return Ok(new { message = "تم تعديل المسار بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  POST api/professional-tracks/{id}/courses
        //  إضافة كورس للمسار — للأدمن
        // ══════════════════════════════════════════════════
        [HttpPost("{id:int}/courses")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddCourse(int id, [FromBody] AddCourseToTrackDto dto)
        {
            await _trackService.AddCourseToTrackAsync(id, dto);
            return Ok(new { message = "تم إضافة الكورس للمسار بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  DELETE api/professional-tracks/{id}/courses/{courseId}
        //  إزالة كورس من المسار — للأدمن
        // ══════════════════════════════════════════════════
        [HttpDelete("{id:int}/courses/{courseId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveCourse(int id, int courseId)
        {
            await _trackService.RemoveCourseFromTrackAsync(id, courseId);
            return Ok(new { message = "تم إزالة الكورس من المسار بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/professional-tracks/{id}/courses/move
        //  تغيير ترتيب كورس — للأدمن
        // ══════════════════════════════════════════════════
        [HttpPatch("{id:int}/courses/move")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MoveCourse(int id, [FromBody] MoveCourseInTrackDto dto)
        {
            await _trackService.MoveCourseInTrackAsync(id, dto);
            return Ok(new { message = "تم تغيير ترتيب الكورس بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/professional-tracks/{id}/activate
        //  تفعيل مسار — للأدمن
        // ══════════════════════════════════════════════════
        [HttpPatch("{id:int}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActivateTrack(int id)
        {
            await _trackService.ActivateTrackAsync(id);
            return Ok(new { message = "تم تفعيل المسار بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/professional-tracks/{id}/deactivate
        //  إيقاف مسار — للأدمن
        // ══════════════════════════════════════════════════
        [HttpPatch("{id:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeactivateTrack(int id)
        {
            await _trackService.DeactivateTrackAsync(id);
            return Ok(new { message = "تم إيقاف المسار بنجاح" });
        }
    }
}