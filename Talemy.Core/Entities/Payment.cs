using Talemy.Core.EntityInterfacesSupport;
using Talemy.Core.Enums;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class Payment : IEntity
    {
        public int Id { get; private set; }
        public int StudentId { get; private set; }
        public int CourseId { get; private set; }
        public decimal Amount { get; private set; }
        public PaymentStatus Status { get; private set; }

        // بيانات الـ Paymob
        public string? PaymobOrderId { get; private set; }
        public string? PaymobTransactionId { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime? PaidAt { get; private set; }

        // Navigation Properties
        public User Student { get; private set; } = null!;
        public Course Course { get; private set; } = null!;

        // Computed
        public bool IsSuccessful => Status == PaymentStatus.Paid;

        private Payment() { }

        public static Payment Create(int studentId, int courseId, decimal amount)
        {
            if (studentId <= 0)
                throw new DomainException("معرف الطالب غير صحيح");

            if (courseId <= 0)
                throw new DomainException("معرف الكورس غير صحيح");

            if (amount <= 0)
                throw new DomainException("المبلغ يجب أن يكون أكبر من صفر");

            return new Payment
            {
                StudentId = studentId,
                CourseId = courseId,
                Amount = amount,
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
        }

        // ══════════════════════════════════════════════════
        //                    Methods
        // ══════════════════════════════════════════════════

        /// <summary>ربط الـ Payment بأوردر الـ Paymob</summary>
        public void SetPaymobOrderId(string paymobOrderId)
        {
            if (string.IsNullOrWhiteSpace(paymobOrderId))
                throw new DomainException("معرف أوردر Paymob غير صحيح");

            PaymobOrderId = paymobOrderId;
        }

        /// <summary>تأكيد الدفع بعد Webhook</summary>
        public void MarkAsPaid(string transactionId)
        {
            if (Status == PaymentStatus.Paid)
                throw new DomainException("تم تأكيد هذه العملية بالفعل");

            if (string.IsNullOrWhiteSpace(transactionId))
                throw new DomainException("معرف المعاملة مطلوب");

            Status = PaymentStatus.Paid;
            PaymobTransactionId = transactionId;
            PaidAt = DateTime.UtcNow;
        }

        /// <summary>فشل الدفع</summary>
        public void MarkAsFailed()
        {
            if (Status == PaymentStatus.Paid)
                throw new DomainException("لا يمكن إلغاء عملية مكتملة");

            Status = PaymentStatus.Failed;
        }
    }
}