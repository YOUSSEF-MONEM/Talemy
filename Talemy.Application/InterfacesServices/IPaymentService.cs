using Talemy.Application.DTOs.Payment;

namespace Talemy.Application.InterfacesServices
{
    public interface IPaymentService
    {
        /// <summary>بدء عملية الدفع — بيرجع الـ Payment URL</summary>
        Task<CheckoutResponseDto> CheckoutAsync(int studentId, int courseId);

        /// <summary>معالجة الـ Webhook من Paymob</summary>
        Task HandleWebhookAsync(Dictionary<string, string> data, string hmac);

        /// <summary>جلب كل مدفوعات الطالب</summary>
        Task<IReadOnlyList<PaymentDto>> GetMyPaymentsAsync(
            int studentId, int page = 1, int pageSize = 20);
    }
}