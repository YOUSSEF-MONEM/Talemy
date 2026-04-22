using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Talemy.Application.InterfacesToExternalServices;
using Talemy.Application.Options;

namespace Talemy.Infrastructure.ExternalServices
{
    public class PaymobService : IPaymobService
    {
        private readonly PaymobOptions _options;
        private readonly HttpClient _httpClient;

        public PaymobService(IOptions<PaymobOptions> options, HttpClient httpClient)
        {
            _options = options.Value;
            _httpClient = httpClient;
        }

        /// <summary>الخطوة 1 — الحصول على Auth Token من Paymob</summary>
        public async Task<string> GetAuthTokenAsync()
        {
            var payload = new { api_key = _options.ApiKey };

            var response = await _httpClient.PostAsJsonAsync(
                "https://accept.paymob.com/api/auth/tokens", payload);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            return result.GetProperty("token").GetString()!;
        }

        /// <summary>الخطوة 2 — إنشاء Order في Paymob</summary>
        public async Task<string> CreateOrderAsync(
            string authToken, decimal amount, string merchantOrderId)
        {
            var payload = new
            {
                auth_token = authToken,
                delivery_needed = false,
                // ✅ Convert.ToInt32 بدل (int) cast عشان rounding صح
                amount_cents = Convert.ToInt32(amount * 100m),
                currency = "EGP",
                merchant_order_id = merchantOrderId,
                items = Array.Empty<object>()
            };

            var response = await _httpClient.PostAsJsonAsync(
                "https://accept.paymob.com/api/ecommerce/orders", payload);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            return result.GetProperty("id").GetInt32().ToString();
        }

        /// <summary>الخطوة 3 — الحصول على Payment Key</summary>
        public async Task<string> GetPaymentKeyAsync(
            string authToken, string paymobOrderId,
            decimal amount, PaymobBillingData billingData)
        {
            var payload = new
            {
                auth_token = authToken,
                // ✅ Convert.ToInt32 هنا برضو
                amount_cents = Convert.ToInt32(amount * 100m),
                expiration = 3600,
                order_id = paymobOrderId,
                billing_data = new
                {
                    first_name = billingData.FirstName,
                    last_name = billingData.LastName,
                    phone_number = billingData.Phone,
                    email = billingData.Email,
                    apartment = "NA",
                    floor = "NA",
                    street = "NA",
                    building = "NA",
                    shipping_method = "NA",
                    postal_code = "NA",
                    city = "NA",
                    country = "EG",
                    state = "NA"
                },
                currency = "EGP",
                integration_id = _options.IntegrationId
            };

            var response = await _httpClient.PostAsJsonAsync(
                "https://accept.paymob.com/api/acceptance/payment_keys", payload);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            return result.GetProperty("token").GetString()!;
        }

        /// <summary>التحقق من صحة الـ HMAC في الـ Webhook</summary>
        public bool VerifyHmac(Dictionary<string, string> data, string receivedHmac)
        {
            var hmacKeys = new[]
            {
                "amount_cents", "created_at", "currency", "error_occured",
                "has_parent_transaction", "id", "integration_id", "is_3d_secure",
                "is_auth", "is_capture", "is_refunded", "is_standalone_payment",
                "is_voided", "order", "owner", "pending",
                "source_data.pan", "source_data.sub_type", "source_data.type",
                "success"
            };

            var concatenated = string.Concat(
                hmacKeys.Select(k => data.TryGetValue(k, out var v) ? v : ""));

            using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(_options.HmacSecret));
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(concatenated));
            var computedHmac = Encoding.UTF8.GetBytes(
                                       BitConverter.ToString(computedHash)
                                           .Replace("-", "")
                                           .ToLower());
            var receivedHmacBytes = Encoding.UTF8.GetBytes(receivedHmac.ToLower());

            // ✅ FixedTimeEquals بدل == عشان نمنع Timing Attack
            return CryptographicOperations.FixedTimeEquals(
                computedHmac, receivedHmacBytes);
        }
    }
}