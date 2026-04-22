// IVideoProgressRepository.cs
using Talemy.Core.Entities;

namespace Talemy.Core.IRepositories
{
    public interface IVideoProgressRepository : IBaseRepository<VideoProgress>
    {
        /// <summary>جلب كل تقدم الطالب في enrollment معين</summary>
        Task<IReadOnlyList<VideoProgress>> GetByEnrollmentAsync(int enrollmentId);

        /// <summary>التحقق من إن الفيديو اتشاف في enrollment معين</summary>
        Task<bool> IsVideoCompletedAsync(int enrollmentId, int videoId);

        /// <summary>جلب progress فيديو معين في enrollment معين</summary>
        Task<VideoProgress?> GetByEnrollmentAndVideoAsync(int enrollmentId, int videoId);

        /// <summary>عدد الفيديوهات المكتملة في enrollment</summary>
        Task<int> GetCompletedCountAsync(int enrollmentId);
    }
}