// IEnrollmentRepository.cs
using Talemy.Core.Entities;

namespace Talemy.Core.IRepositories
{
    public interface IEnrollmentRepository : IBaseRepository<Enrollment>
    {
        /// <summary>جلب كل اشتراكات طالب معين</summary>
        Task<IReadOnlyList<Enrollment>> GetByStudentAsync(int studentId);

        /// <summary>جلب اشتراك طالب في كورس معين مع التفاصيل</summary>
        Task<Enrollment?> GetByStudentAndCourseAsync(int studentId, int courseId);

        /// <summary>التحقق من إن الطالب مشترك في الكورس</summary>
        Task<bool> IsEnrolledAsync(int studentId, int courseId);

        /// <summary>جلب اشتراك مع كل الـ VideoProgresses</summary>
        Task<Enrollment?> GetWithProgressAsync(int enrollmentId);

        /// <summary>جلب كل اشتراكات طالب مع تفاصيل الكورسات</summary>
        Task<IReadOnlyList<Enrollment>> GetByStudentWithCoursesAsync(int studentId);
    }
}