// IGuardianService.cs
using Talemy.Application.DTOs.Guardian;

namespace Talemy.Application.InterfacesServices
{
    public interface IGuardianService
    {
        /// <summary>جلب كل الطلاب التابعين للـ Guardian</summary>
        Task<IReadOnlyList<StudentSummaryDto>> GetMyStudentsAsync(int guardianId);

        /// <summary>جلب نظرة عامة على طالب معين — كورساته وتقدمه</summary>
        Task<StudentOverviewDto> GetStudentOverviewAsync(int guardianId, int studentId);

        /// <summary>جلب تفاصيل تقدم طالب في كورس معين</summary>
        Task<StudentCourseProgressDto> GetStudentCourseProgressAsync(
            int guardianId, int studentId, int courseId);

        /// <summary>إضافة طالب للـ Guardian — بواسطة الأدمن</summary>
        Task AddStudentAsync(int guardianId, AddStudentToGuardianDto dto);

        /// <summary>إزالة طالب من الـ Guardian — بواسطة الأدمن</summary>
        Task RemoveStudentAsync(int guardianId, int studentId);
    }
}