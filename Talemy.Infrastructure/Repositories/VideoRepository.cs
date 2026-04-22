// VideoRepository.cs
using Microsoft.EntityFrameworkCore;
using Talemy.Core.Entities;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class VideoRepository : BaseRepository<Video>, IVideoRepository
    {
        public VideoRepository(TalemyDbContext context) : base(context) { }

        /// <summary>جلب كل فيديوهات كورس معين مرتبة حسب الـ Order</summary>
        public async Task<IReadOnlyList<Video>> GetByCourseAsync(int courseId)
        {
            return await _context.Videos
                .AsNoTracking()
                .Where(v => v.CourseId == courseId)
                .OrderBy(v => v.Order)
                .ToListAsync();
        }

        /// <summary>جلب آخر Order موجود في الكورس عشان نضيف فيديو جديد بعده</summary>
        public async Task<int> GetLastOrderByCourseAsync(int courseId)
        {
            var last = await _context.Videos
                .Where(v => v.CourseId == courseId)
                .MaxAsync(v => (int?)v.Order);

            return last ?? 0;
        }

        /// <summary>التحقق من وجود Order معين في الكورس</summary>
        public async Task<bool> OrderExistsInCourseAsync(int courseId, int order)
        {
            return await _context.Videos
                .AnyAsync(v => v.CourseId == courseId && v.Order == order);
        }
    }
}