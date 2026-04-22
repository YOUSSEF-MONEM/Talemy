// IEnrollmentService.cs
using Talemy.Application.DTOs.Enrollment;

namespace Talemy.Application.InterfacesServices
{
    public interface IEnrollmentService
    {
        /// <summary>جلب كل اشتراكات الطالب</summary>
        Task<IReadOnlyList<EnrollmentDto>> GetMyEnrollmentsAsync(int studentId);

        /// <summary>جلب تفاصيل اشتراك معين مع تقدم الفيديوهات</summary>
        Task<EnrollmentDetailsDto> GetEnrollmentDetailsAsync(int studentId, int courseId);

        /// <summary>اشتراك في كورس مجاني</summary>
        Task<EnrollmentDto> EnrollFreeAsync(int studentId, int courseId);

        /// <summary>اشتراك في كورس مدفوع بعد الدفع</summary>
        //Task<EnrollmentDto> EnrollPaidAsync(int studentId, int courseId);

        /// <summary>تسجيل إتمام مشاهدة فيديو</summary>
        Task MarkVideoCompletedAsync(int studentId, int courseId, int videoId);
    }
}