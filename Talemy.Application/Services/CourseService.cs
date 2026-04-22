// CourseService.cs
using Talemy.Application.DTOs.Courses;
using Talemy.Application.DTOs.Videos;
using Talemy.Application.InterfacesServices;
using Talemy.Core;
using Talemy.Core.Entities;
using Talemy.Core.Enums;
using Talemy.Core.Exceptions;

namespace Talemy.Application.Services
{
    public class CourseService(IUnitOfWork _uow) : ICourseService
    {
        /// <summary>جلب كورس بالتفاصيل كاملة</summary>
        public async Task<CourseDetailsDto> GetCourseDetailsAsync(int courseId)
        {
            var course = await _uow.Courses.GetCourseWithDetailsAsync(courseId)
                ?? throw new NotFoundException("Course", courseId);

            return MapToDetailsDto(course);
        }

        /// <summary>جلب كورسات مرحلة تعليمية معينة</summary>
        public async Task<IReadOnlyList<CourseDto>> GetAcademicCoursesAsync(
            EducationalStageName stage, int? yearNumber, TermNumber? term,
            int page = 1, int pageSize = 20)
        {
            var courses = await _uow.Courses.GetByStageAsync(stage, yearNumber, term, page, pageSize);
            return courses.Select(MapToDto).ToList();
        }

        /// <summary>جلب كورسات مدرس معين</summary>
        public async Task<IReadOnlyList<CourseDto>> GetInstructorCoursesAsync(
            int instructorId, int page = 1, int pageSize = 20)
        {
            var courses = await _uow.Courses.GetByInstructorAsync(instructorId, page, pageSize);
            return courses.Select(MapToDto).ToList();
        }

        /// <summary>بحث عن كورس بالعنوان</summary>
        public async Task<IReadOnlyList<CourseDto>> SearchCoursesAsync(
            string title, int page = 1, int pageSize = 20)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new BadRequestException("كلمة البحث مطلوبة");

            var courses = await _uow.Courses.SearchByTitleAsync(title, page, pageSize);
            return courses.Select(MapToDto).ToList();
        }

        /// <summary>إنشاء كورس أكاديمي — للمدرس</summary>
        public async Task<CourseDto> CreateAcademicCourseAsync(
            int instructorId, CreateAcademicCourseDto dto)
        {
            if (await _uow.Courses.ExistsByTitleForInstructorAsync(dto.Title, instructorId))
                throw new BadRequestException("لديك كورس بنفس العنوان بالفعل");

            var course = Course.CreateAcademic(
                dto.Title, dto.Description, dto.ImageUrl,
                dto.Price, dto.Stage, dto.YearNumber, dto.Term);

            await _uow.Courses.AddAsync(course);
            await _uow.SaveChangesAsync();

            return MapToDto(course);
        }

        /// <summary>إنشاء كورس مهني — للمدرس</summary>
        public async Task<CourseDto> CreateProfessionalCourseAsync(
            int instructorId, CreateProfessionalCourseDto dto)
        {
            if (await _uow.Courses.ExistsByTitleForInstructorAsync(dto.Title, instructorId))
                throw new BadRequestException("لديك كورس بنفس العنوان بالفعل");

            var course = Course.CreateProfessional(
                dto.Title, dto.Description, dto.ImageUrl, dto.Price);

            await _uow.Courses.AddAsync(course);
            await _uow.SaveChangesAsync();

            return MapToDto(course);
        }

        /// <summary>تعديل بيانات كورس — للمدرس أو الأدمن</summary>
        public async Task UpdateCourseAsync(int courseId, int requesterId, UpdateCourseDto dto)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId)
                ?? throw new NotFoundException("Course", courseId);

            if (course.InstructorId != requesterId)
                throw new ForbiddenException("ليس لديك صلاحية تعديل هذا الكورس");

            course.Update(dto.Title, dto.Description, dto.ImageUrl, dto.Price);
            await _uow.SaveChangesAsync();
        }

        /// <summary>نشر الكورس — للمدرس</summary>
        public async Task PublishCourseAsync(int courseId, int instructorId)
        {
            var course = await _uow.Courses.GetCourseWithDetailsAsync(courseId)
                ?? throw new NotFoundException("Course", courseId);

            if (course.InstructorId != instructorId)
                throw new ForbiddenException("ليس لديك صلاحية نشر هذا الكورس");

            if (!course.Videos.Any())
                throw new BadRequestException("لا يمكن نشر كورس بدون فيديوهات");

            course.Publish();
            await _uow.SaveChangesAsync();
        }

        /// <summary>إلغاء نشر الكورس — للمدرس أو الأدمن</summary>
        public async Task UnpublishCourseAsync(int courseId, int requesterId)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId)
                ?? throw new NotFoundException("Course", courseId);

            if (course.InstructorId != requesterId)
                throw new ForbiddenException("ليس لديك صلاحية إلغاء نشر هذا الكورس");

            course.Unpublish();
            await _uow.SaveChangesAsync();
        }

        /// <summary>حذف كورس — للأدمن فقط</summary>
        public async Task DeleteCourseAsync(int courseId)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId)
                ?? throw new NotFoundException("Course", courseId);

            _uow.Courses.Delete(course);
            await _uow.SaveChangesAsync();
        }

        // ══ Mappers ═══════════════════════════════════════

        private static CourseDto MapToDto(Course course) => new()
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            ImageUrl = course.ImageUrl,
            Price = course.Price,
            IsFree = course.IsFree,
            IsPublished = course.IsPublished,
            Stage = course.Stage?.ToString(),
            YearNumber = course.YearNumber,
            Term = course.Term?.ToString(),
            InstructorName = course.Instructor?.FullName ?? string.Empty,
            VideoCount = course.Videos.Count,
            CreatedAt = course.CreatedAt
        };

        private static CourseDetailsDto MapToDetailsDto(Course course) => new()
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            ImageUrl = course.ImageUrl,
            Price = course.Price,
            IsFree = course.IsFree,
            IsPublished = course.IsPublished,
            Stage = course.Stage?.ToString(),
            YearNumber = course.YearNumber,
            Term = course.Term?.ToString(),
            InstructorName = course.Instructor?.FullName ?? string.Empty,
            VideoCount = course.Videos.Count,
            CreatedAt = course.CreatedAt,
            Videos = course.Videos
                .OrderBy(v => v.Order)
                .Select(v => new VideoDto
                {
                    Id = v.Id,
                    Title = v.Title,
                    Description = v.Description,
                    Url = v.Url,
                    Order = v.Order,
                    IsFree = v.IsFree
                }).ToList()
        };
    }
}