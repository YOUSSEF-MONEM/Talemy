using Microsoft.EntityFrameworkCore;
using Talemy.Core.Entities;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class PaymentRepository : BaseRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(TalemyDbContext context) : base(context) { }

        /// <summary>جلب Payment بالـ Paymob Order Id</summary>
        public async Task<Payment?> GetByPaymobOrderIdAsync(string paymobOrderId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.PaymobOrderId == paymobOrderId);
        }

        /// <summary>جلب Payment بالـ Transaction Id</summary>
        public async Task<Payment?> GetByTransactionIdAsync(string transactionId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.PaymobTransactionId == transactionId);
        }

        /// <summary>التحقق من وجود دفع ناجح للطالب في الكورس</summary>
        public async Task<bool> HasSuccessfulPaymentAsync(int studentId, int courseId)
        {
            return await _context.Payments
                .AnyAsync(p => p.StudentId == studentId
                            && p.CourseId == courseId
                            && p.Status == Talemy.Core.Enums.PaymentStatus.Paid);
        }

        /// <summary>جلب كل مدفوعات طالب معين</summary>
        public async Task<IReadOnlyList<Payment>> GetByStudentAsync(
            int studentId, int page = 1, int pageSize = 20)
        {
            return await _context.Payments
                .AsNoTracking()
                .Include(p => p.Course)
                .Where(p => p.StudentId == studentId)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}