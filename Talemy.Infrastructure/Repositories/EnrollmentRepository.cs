// EnrollmentRepository.cs
using Microsoft.EntityFrameworkCore;
using Talemy.Core.Entities;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class EnrollmentRepository : BaseRepository<Enrollment>, IEnrollmentRepository
    {
        public EnrollmentRepository(TalemyDbContext context) : base(context) { }

        /// <summary>جلب كل اشتراكات طالب معين</summary>
        public async Task<IReadOnlyList<Enrollment>> GetByStudentAsync(int studentId)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.StudentId == studentId && e.IsActive)
                .OrderByDescending(e => e.EnrolledAt)
                .ToListAsync();
        }

        /// <summary>جلب اشتراك طالب في كورس معين مع التفاصيل</summary>
        public async Task<Enrollment?> GetByStudentAndCourseAsync(int studentId, int courseId)
        {
            return await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.StudentId == studentId
                                       && e.CourseId == courseId
                                       && e.IsActive);
        }

        /// <summary>التحقق من إن الطالب مشترك في الكورس</summary>
        public async Task<bool> IsEnrolledAsync(int studentId, int courseId)
        {
            return await _context.Enrollments
                .AnyAsync(e => e.StudentId == studentId
                            && e.CourseId == courseId
                            && e.IsActive);
        }

        /// <summary>جلب اشتراك مع كل الـ VideoProgresses</summary>
        public async Task<Enrollment?> GetWithProgressAsync(int enrollmentId)
        {
            return await _context.Enrollments
                .Include(e => e.VideoProgresses)
                    .ThenInclude(vp => vp.Video)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Videos.OrderBy(v => v.Order))
                .FirstOrDefaultAsync(e => e.Id == enrollmentId);
        }

        /// <summary>جلب كل اشتراكات طالب مع تفاصيل الكورسات</summary>
        public async Task<IReadOnlyList<Enrollment>> GetByStudentWithCoursesAsync(int studentId)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Include(e => e.Course)
                .Include(e => e.VideoProgresses)
                .Where(e => e.StudentId == studentId && e.IsActive)
                .OrderByDescending(e => e.EnrolledAt)
                .ToListAsync();
        }
    }
}