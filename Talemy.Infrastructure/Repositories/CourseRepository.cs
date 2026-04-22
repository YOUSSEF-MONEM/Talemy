// CourseRepository.cs
using Microsoft.EntityFrameworkCore;
using Talemy.Core.Entities;
using Talemy.Core.Enums;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class CourseRepository : BaseRepository<Course>, ICourseRepository
    {
        public CourseRepository(TalemyDbContext context) : base(context) { }

        /// <summary>جلب الكورس مع الفيديوهات والمدرس</summary>
        public async Task<Course?> GetCourseWithDetailsAsync(int courseId)
        {
            return await _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Videos.OrderBy(v => v.Order))
                .FirstOrDefaultAsync(c => c.Id == courseId);
        }

        /// <summary>جلب كل كورسات مرحلة تعليمية معينة مع pagination</summary>
        /// كورسات سنة أولى ابتدائي ترم أول
        public async Task<IReadOnlyList<Course>> GetByStageAsync(
            EducationalStageName stage, int? yearNumber, TermNumber? term,
            int page = 1, int pageSize = 20)
        {
            return await _context.Courses
                .AsNoTracking()
                .Where(c => c.Stage == stage
                         && c.YearNumber == yearNumber
                         && c.Term == term
                         && c.IsPublished)
                .OrderBy(c => c.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>جلب كل كورسات مدرس معين مع pagination</summary>
        public async Task<IReadOnlyList<Course>> GetByInstructorAsync(
            int instructorId, int page = 1, int pageSize = 20)
        {
            return await _context.Courses
                .AsNoTracking()
                .Where(c => c.InstructorId == instructorId)
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>بحث بالعنوان مع pagination</summary>
        public async Task<IReadOnlyList<Course>> SearchByTitleAsync(
            string title, int page = 1, int pageSize = 20)
        {
            return await _context.Courses
                .AsNoTracking()
                .Where(c => c.Title.Contains(title) && c.IsPublished)
                .OrderBy(c => c.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>التحقق من وجود كورس بنفس العنوان للمدرس</summary>
        public async Task<bool> ExistsByTitleForInstructorAsync(string title, int instructorId)
        {
            return await _context.Courses
                .AnyAsync(c => c.Title == title && c.InstructorId == instructorId);
        }
    }
}