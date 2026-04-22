using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talemy.Application.InterfacesServices;

namespace Talemy.API.Controllers
{
    [Route("api/payments")]
    [ApiController]
    public class PaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // ══════════════════════════════════════════════════
        //  POST api/payments/checkout/{courseId}
        //  بدء عملية الدفع — بيرجع Payment URL
        // ══════════════════════════════════════════════════
        [HttpPost("checkout/{courseId:int}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Checkout(int courseId)
        {
            var result = await _paymentService
                .CheckoutAsync(GetCurrentUserId(), courseId);
            return Ok(result);
        }

        // ══════════════════════════════════════════════════
        //  POST api/payments/webhook
        //  استقبال الـ Webhook من Paymob — بدون Auth
        // ══════════════════════════════════════════════════
        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> Webhook()
        {
            // Paymob بيبعت الـ HMAC في الـ Query String
            var hmac = Request.Query["hmac"].ToString();

            // قراءة الـ Body كـ Form
            var form = await Request.ReadFormAsync();
            var data = form.ToDictionary(
                k => k.Key,
                v => v.Value.ToString());

            await _paymentService.HandleWebhookAsync(data, hmac);

            // Paymob بيحتاج 200 OK عشان ما يعيدش الـ Webhook
            return Ok();
        }

        // ══════════════════════════════════════════════════
        //  GET api/payments
        //  جلب كل مدفوعات الطالب
        // ══════════════════════════════════════════════════
        [HttpGet]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyPayments(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var payments = await _paymentService
                .GetMyPaymentsAsync(GetCurrentUserId(), page, pageSize);
            return Ok(payments);
        }
    }
}