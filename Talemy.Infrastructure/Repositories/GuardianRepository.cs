// GuardianRepository.cs
using Microsoft.EntityFrameworkCore;
using Talemy.Core.Entities;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class GuardianRepository : IGuardianRepository
    {
        private readonly TalemyDbContext _context;

        public GuardianRepository(TalemyDbContext context)
        {
            _context = context;
        }

        /// <summary>جلب كل الطلاب التابعين للـ Guardian</summary>
        public async Task<IReadOnlyList<GuardianStudent>> GetStudentsAsync(int guardianId)
        {
            return await _context.GuardianStudents
                .AsNoTracking()
                .Include(gs => gs.Student)
                .Where(gs => gs.GuardianId == guardianId)
                .OrderBy(gs => gs.CreatedAt)
                .ToListAsync();
        }

        /// <summary>التحقق من إن الـ Guardian مسؤول عن الطالب ده</summary>
        public async Task<bool> IsGuardianOfAsync(int guardianId, int studentId)
        {
            return await _context.GuardianStudents
                .AnyAsync(gs => gs.GuardianId == guardianId
                             && gs.StudentId == studentId);
        }

        /// <summary>إضافة طالب للـ Guardian</summary>
        public async Task AddStudentAsync(GuardianStudent guardianStudent)
        {
            await _context.GuardianStudents.AddAsync(guardianStudent);
        }

        /// <summary>إزالة طالب من الـ Guardian</summary>
        public async Task RemoveStudentAsync(int guardianId, int studentId)
        {
            var relation = await _context.GuardianStudents
                .FirstOrDefaultAsync(gs => gs.GuardianId == guardianId
                                        && gs.StudentId == studentId);

            if (relation is not null)
                _context.GuardianStudents.Remove(relation);
        }

        /// <summary>التحقق من وجود العلاقة بالفعل</summary>
        public async Task<bool> RelationExistsAsync(int guardianId, int studentId)
        {
            return await _context.GuardianStudents
                .AnyAsync(gs => gs.GuardianId == guardianId
                             && gs.StudentId == studentId);
        }
    }
}