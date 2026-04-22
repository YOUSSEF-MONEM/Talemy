// CoursesController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talemy.Application.DTOs.Courses;
using Talemy.Application.DTOs.Videos;
using Talemy.Application.InterfacesServices;
using Talemy.Core.Enums;

namespace Talemy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : BaseController
    {
        private readonly ICourseService _courseService;
        private readonly IVideoService _videoService;

        public CoursesController(ICourseService courseService, IVideoService videoService)
        {
            _courseService = courseService;
            _videoService = videoService;
        }

        // ══════════════════════════════════════════════════
        //  GET api/courses/{id}
        //  جلب تفاصيل كورس
        // ══════════════════════════════════════════════════
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCourse(int id)
        {
            var course = await _courseService.GetCourseDetailsAsync(id);
            return Ok(course);
        }

        // ══════════════════════════════════════════════════
        //  GET api/courses/academic?stage=1&year=1&term=1
        //  جلب كورسات أكاديمية
        // ══════════════════════════════════════════════════
        [HttpGet("academic")]
        public async Task<IActionResult> GetAcademicCourses(
            [FromQuery] EducationalStageName stage,
            [FromQuery] int? year,
            [FromQuery] TermNumber? term,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var courses = await _courseService.GetAcademicCoursesAsync(stage, year, term, page, pageSize);
            return Ok(courses);
        }

        // ══════════════════════════════════════════════════
        //  GET api/courses/search?title=رياضيات
        //  بحث بالعنوان
        // ══════════════════════════════════════════════════
        [HttpGet("search")]
        public async Task<IActionResult> SearchCourses(
            [FromQuery] string title,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var courses = await _courseService.SearchCoursesAsync(title, page, pageSize);
            return Ok(courses);
        }

        // ══════════════════════════════════════════════════
        //  GET api/courses/instructor/{id}
        //  جلب كورسات مدرس معين
        // ══════════════════════════════════════════════════
        [HttpGet("instructor/{id:int}")]
        public async Task<IActionResult> GetInstructorCourses(
            int id,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var courses = await _courseService.GetInstructorCoursesAsync(id, page, pageSize);
            return Ok(courses);
        }

        // ══════════════════════════════════════════════════
        //  POST api/courses/academic
        //  إنشاء كورس أكاديمي — للمدرس
        // ══════════════════════════════════════════════════
        [HttpPost("academic")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> CreateAcademicCourse([FromBody] CreateAcademicCourseDto dto)
        {
            var course = await _courseService.CreateAcademicCourseAsync(GetCurrentUserId(), dto);
            return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
        }

        // ══════════════════════════════════════════════════
        //  POST api/courses/professional
        //  إنشاء كورس مهني — للمدرس
        // ══════════════════════════════════════════════════
        [HttpPost("professional")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> CreateProfessionalCourse([FromBody] CreateProfessionalCourseDto dto)
        {
            var course = await _courseService.CreateProfessionalCourseAsync(GetCurrentUserId(), dto);
            return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
        }

        // ══════════════════════════════════════════════════
        //  PUT api/courses/{id}
        //  تعديل كورس — للمدرس
        // ══════════════════════════════════════════════════
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseDto dto)
        {
            await _courseService.UpdateCourseAsync(id, GetCurrentUserId(), dto);
            return Ok(new { message = "تم تعديل الكورس بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/courses/{id}/publish
        //  نشر كورس — للمدرس
        // ══════════════════════════════════════════════════
        [HttpPatch("{id:int}/publish")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> PublishCourse(int id)
        {
            await _courseService.PublishCourseAsync(id, GetCurrentUserId());
            return Ok(new { message = "تم نشر الكورس بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/courses/{id}/unpublish
        //  إلغاء نشر كورس — للمدرس أو الأدمن
        // ══════════════════════════════════════════════════
        [HttpPatch("{id:int}/unpublish")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> UnpublishCourse(int id)
        {
            await _courseService.UnpublishCourseAsync(id, GetCurrentUserId());
            return Ok(new { message = "تم إلغاء نشر الكورس" });
        }

        // ══════════════════════════════════════════════════
        //  DELETE api/courses/{id}
        //  حذف كورس — للأدمن فقط
        // ══════════════════════════════════════════════════
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            await _courseService.DeleteCourseAsync(id);
            return Ok(new { message = "تم حذف الكورس بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  GET api/courses/{id}/videos
        //  جلب فيديوهات كورس
        // ══════════════════════════════════════════════════
        [HttpGet("{id:int}/videos")]
        public async Task<IActionResult> GetCourseVideos(int id)
        {
            var videos = await _videoService.GetCourseVideosAsync(id);
            return Ok(videos);
        }

        // ══════════════════════════════════════════════════
        //  POST api/courses/{id}/videos
        //  إضافة فيديو — للمدرس
        // ══════════════════════════════════════════════════
        [HttpPost("{id:int}/videos")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> AddVideo(int id, [FromBody] CreateVideoDto dto)
        {
            var video = await _videoService.AddVideoAsync(id, GetCurrentUserId(), dto);
            return Ok(video);
        }

        // ══════════════════════════════════════════════════
        //  PUT api/courses/{id}/videos/{videoId}
        //  تعديل فيديو — للمدرس
        // ══════════════════════════════════════════════════
        [HttpPut("{id:int}/videos/{videoId:int}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> UpdateVideo(int id, int videoId, [FromBody] UpdateVideoDto dto)
        {
            await _videoService.UpdateVideoAsync(videoId, GetCurrentUserId(), dto);
            return Ok(new { message = "تم تعديل الفيديو بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  DELETE api/courses/{id}/videos/{videoId}
        //  حذف فيديو — للمدرس أو الأدمن
        // ══════════════════════════════════════════════════
        [HttpDelete("{id:int}/videos/{videoId:int}")]
        [Authorize(Roles = "Teacher,Admin")]
        public async Task<IActionResult> DeleteVideo(int id, int videoId)
        {
            await _videoService.DeleteVideoAsync(videoId, GetCurrentUserId());
            return Ok(new { message = "تم حذف الفيديو بنجاح" });
        }
    }
}