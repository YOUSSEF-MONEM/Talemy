// ICourseRepository.cs
using Talemy.Core.Entities;
using Talemy.Core.Enums;

namespace Talemy.Core.IRepositories
{
    public interface ICourseRepository : IBaseRepository<Course>
    {
        /// <summary>جلب الكورس مع الفيديوهات والمدرس</summary>
        Task<Course?> GetCourseWithDetailsAsync(int courseId);

        /// <summary>جلب كل كورسات مرحلة تعليمية معينة مع pagination</summary>
        Task<IReadOnlyList<Course>> GetByStageAsync(
            EducationalStageName stage, int? yearNumber, TermNumber? term,
            int page = 1, int pageSize = 20);

        /// <summary>جلب كل كورسات مدرس معين مع pagination</summary>
        Task<IReadOnlyList<Course>> GetByInstructorAsync(
            int instructorId,
            int page = 1, int pageSize = 20);

        /// <summary>بحث بالعنوان مع pagination</summary>
        Task<IReadOnlyList<Course>> SearchByTitleAsync(
            string title,
            int page = 1, int pageSize = 20);

        /// <summary>التحقق من وجود كورس بنفس العنوان للمدرس</summary>
        Task<bool> ExistsByTitleForInstructorAsync(string title, int instructorId);
    }
}