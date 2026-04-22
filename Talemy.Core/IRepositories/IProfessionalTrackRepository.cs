// IProfessionalTrackRepository.cs
using Talemy.Core.Entities;

namespace Talemy.Core.IRepositories
{
    public interface IProfessionalTrackRepository : IBaseRepository<ProfessionalTrack>
    {
        /// <summary>جلب المسار مع الكورسات مرتبة حسب الـ Order</summary>
        Task<ProfessionalTrack?> GetTrackWithCoursesAsync(int trackId);

        /// <summary>جلب كل المسارات النشطة مع pagination</summary>
        Task<IReadOnlyList<ProfessionalTrack>> GetActiveTracksAsync(
            int page = 1, int pageSize = 20);

        /// <summary>التحقق من وجود مسار بنفس الاسم</summary>
        Task<bool> ExistsByNameAsync(string name);
    }
}