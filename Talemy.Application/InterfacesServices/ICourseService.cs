using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Application.DTOs.Courses;
using Talemy.Core.Enums;

namespace Talemy.Application.InterfacesServices
{
    public interface ICourseService
    {
        /// <summary>جلب كورس بالتفاصيل كاملة</summary>
        Task<CourseDetailsDto> GetCourseDetailsAsync(int courseId);

        /// <summary>جلب كورسات مرحلة تعليمية معينة</summary>
        Task<IReadOnlyList<CourseDto>> GetAcademicCoursesAsync(
            EducationalStageName stage, int? yearNumber, TermNumber? term,
            int page = 1, int pageSize = 20);

        /// <summary>جلب كورسات مدرس معين</summary>
        Task<IReadOnlyList<CourseDto>> GetInstructorCoursesAsync(
            int instructorId, int page = 1, int pageSize = 20);

        /// <summary>بحث عن كورس بالعنوان</summary>
        Task<IReadOnlyList<CourseDto>> SearchCoursesAsync(
            string title, int page = 1, int pageSize = 20);

        /// <summary>إنشاء كورس أكاديمي — للمدرس</summary>
        Task<CourseDto> CreateAcademicCourseAsync(int instructorId, CreateAcademicCourseDto dto);

        /// <summary>إنشاء كورس مهني — للمدرس</summary>
        Task<CourseDto> CreateProfessionalCourseAsync(int instructorId, CreateProfessionalCourseDto dto);

        /// <summary>تعديل بيانات كورس — للمدرس أو الأدمن</summary>
        Task UpdateCourseAsync(int courseId, int requesterId, UpdateCourseDto dto);

        /// <summary>نشر الكورس — للمدرس</summary>
        Task PublishCourseAsync(int courseId, int instructorId);

        /// <summary>إلغاء نشر الكورس — للمدرس أو الأدمن</summary>
        Task UnpublishCourseAsync(int courseId, int requesterId);

        /// <summary>حذف كورس — للأدمن فقط</summary>
        Task DeleteCourseAsync(int courseId);
    }
}
