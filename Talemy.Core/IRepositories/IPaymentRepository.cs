using Talemy.Core.Entities;

namespace Talemy.Core.IRepositories
{
    public interface IPaymentRepository : IBaseRepository<Payment>
    {
        /// <summary>جلب Payment بالـ Paymob Order Id</summary>
        Task<Payment?> GetByPaymobOrderIdAsync(string paymobOrderId);

        /// <summary>جلب Payment بالـ Transaction Id</summary>
        Task<Payment?> GetByTransactionIdAsync(string transactionId);

        /// <summary>التحقق من وجود دفع ناجح للطالب في الكورس</summary>
        Task<bool> HasSuccessfulPaymentAsync(int studentId, int courseId);

        /// <summary>جلب كل مدفوعات طالب معين</summary>
        Task<IReadOnlyList<Payment>> GetByStudentAsync(
            int studentId, int page = 1, int pageSize = 20);
    }
}