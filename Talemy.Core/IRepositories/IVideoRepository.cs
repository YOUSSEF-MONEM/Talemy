// IVideoRepository.cs
using Talemy.Core.Entities;

namespace Talemy.Core.IRepositories
{
    public interface IVideoRepository : IBaseRepository<Video>
    {
        /// <summary>جلب كل فيديوهات كورس معين مرتبة حسب الـ Order</summary>
        Task<IReadOnlyList<Video>> GetByCourseAsync(int courseId);

        /// <summary>جلب آخر Order موجود في الكورس عشان نضيف فيديو جديد بعده</summary>
        Task<int> GetLastOrderByCourseAsync(int courseId);

        /// <summary>التحقق من وجود Order معين في الكورس</summary>
        Task<bool> OrderExistsInCourseAsync(int courseId, int order);
    }
}