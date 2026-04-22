// ProfessionalTrackRepository.cs
using Microsoft.EntityFrameworkCore;
using Talemy.Core.Entities;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class ProfessionalTrackRepository : BaseRepository<ProfessionalTrack>, IProfessionalTrackRepository
    {
        public ProfessionalTrackRepository(TalemyDbContext context) : base(context) { }

        /// <summary>جلب المسار مع الكورسات مرتبة حسب الـ Order</summary>
        public async Task<ProfessionalTrack?> GetTrackWithCoursesAsync(int trackId)
        {
            return await _context.ProfessionalTracks
                .Include(t => t.TrackCourses.OrderBy(tc => tc.Order))
                    .ThenInclude(tc => tc.Course)
                .FirstOrDefaultAsync(t => t.Id == trackId);
        }

        /// <summary>جلب كل المسارات النشطة مع pagination</summary>
        public async Task<IReadOnlyList<ProfessionalTrack>> GetActiveTracksAsync(
            int page = 1, int pageSize = 20)
        {
            return await _context.ProfessionalTracks
                .AsNoTracking()
                .Where(t => t.IsActive)
                .OrderBy(t => t.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>التحقق من وجود مسار بنفس الاسم</summary>
        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.ProfessionalTracks
                .AnyAsync(t => t.Name == name);
        }
    }
}