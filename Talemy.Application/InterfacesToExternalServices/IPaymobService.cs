namespace Talemy.Application.InterfacesToExternalServices
{
    public interface IPaymobService
    {
        /// <summary>الخطوة 1 — الحصول على Auth Token من Paymob</summary>
        Task<string> GetAuthTokenAsync();

        /// <summary>الخطوة 2 — إنشاء Order في Paymob</summary>
        Task<string> CreateOrderAsync(string authToken, decimal amount, string merchantOrderId);

        /// <summary>الخطوة 3 — الحصول على Payment Key</summary>
        Task<string> GetPaymentKeyAsync(
            string authToken, string paymobOrderId,
            decimal amount, PaymobBillingData billingData);

        /// <summary>التحقق من صحة الـ HMAC في الـ Webhook</summary>
        bool VerifyHmac(Dictionary<string, string> data, string receivedHmac);
    }

    public class PaymobBillingData
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = "NA";
    }
}