// VideoProgressRepository.cs
using Microsoft.EntityFrameworkCore;
using Talemy.Core.Entities;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class VideoProgressRepository : BaseRepository<VideoProgress>, IVideoProgressRepository
    {
        public VideoProgressRepository(TalemyDbContext context) : base(context) { }

        /// <summary>جلب كل تقدم الطالب في enrollment معين</summary>
        public async Task<IReadOnlyList<VideoProgress>> GetByEnrollmentAsync(int enrollmentId)
        {
            return await _context.VideoProgresses
                .AsNoTracking()
                .Include(vp => vp.Video)
                .Where(vp => vp.EnrollmentId == enrollmentId)
                .OrderBy(vp => vp.Video.Order)
                .ToListAsync();
        }

        /// <summary>التحقق من إن الفيديو اتشاف في enrollment معين</summary>
        public async Task<bool> IsVideoCompletedAsync(int enrollmentId, int videoId)
        {
            return await _context.VideoProgresses
                .AnyAsync(vp => vp.EnrollmentId == enrollmentId
                             && vp.VideoId == videoId
                             && vp.IsCompleted);
        }

        /// <summary>جلب progress فيديو معين في enrollment معين</summary>
        public async Task<VideoProgress?> GetByEnrollmentAndVideoAsync(int enrollmentId, int videoId)
        {
            return await _context.VideoProgresses
                .FirstOrDefaultAsync(vp => vp.EnrollmentId == enrollmentId
                                        && vp.VideoId == videoId);
        }

        /// <summary>عدد الفيديوهات المكتملة في enrollment</summary>
        public async Task<int> GetCompletedCountAsync(int enrollmentId)
        {
            return await _context.VideoProgresses
                .CountAsync(vp => vp.EnrollmentId == enrollmentId
                               && vp.IsCompleted);
        }
    }
}