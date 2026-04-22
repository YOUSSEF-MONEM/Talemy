using Talemy.Application.DTOs.Payment;
using Talemy.Application.InterfacesToExternalServices;
using Talemy.Application.InterfacesServices;
using Talemy.Core;
using Talemy.Core.Entities;
using Talemy.Core.Exceptions;
using Microsoft.Extensions.Options;
using Talemy.Application.Options;


namespace Talemy.Application.Services
{
    public class PaymentService(
        IUnitOfWork _uow,
        IPaymobService _paymob,
        EnrollmentService _enrollmentService,  // ← concrete class مش Interface
        IOptions<PaymobOptions> _paymobOptions,
        INotificationService _notificationService) : IPaymentService
    {
        /// <summary>بدء عملية الدفع — بيرجع الـ Payment URL</summary>
        public async Task<CheckoutResponseDto> CheckoutAsync(int studentId, int courseId)
        {
            var course = await _uow.Courses.GetByIdAsync(courseId)
                ?? throw new NotFoundException("Course", courseId);

            if (course.IsFree)
                throw new BadRequestException("هذا الكورس مجاني، لا يحتاج دفع");

            if (!course.IsPublished)
                throw new BadRequestException("هذا الكورس غير متاح حالياً");

            if (await _uow.Enrollments.IsEnrolledAsync(studentId, courseId))
                throw new BadRequestException("أنت مشترك في هذا الكورس بالفعل");

            if (await _uow.Payments.HasSuccessfulPaymentAsync(studentId, courseId))
                throw new BadRequestException("لديك دفع ناجح لهذا الكورس بالفعل");

            var student = await _uow.Users.GetByIdAsync(studentId)
                ?? throw new NotFoundException("Student", studentId);

            // إنشاء Payment record بحالة Pending
            var payment = Payment.Create(studentId, courseId, course.Price);
            await _uow.Payments.AddAsync(payment);
            await _uow.SaveChangesAsync();

            // الخطوة 1 — Auth Token
            var authToken = await _paymob.GetAuthTokenAsync();

            // الخطوة 2 — إنشاء Order في Paymob
            var paymobOrderId = await _paymob.CreateOrderAsync(
                authToken,
                course.Price,
                payment.Id.ToString());

            payment.SetPaymobOrderId(paymobOrderId);
            await _uow.SaveChangesAsync();

            // الخطوة 3 — Payment Key
            var billingData = new PaymobBillingData
            {
                FirstName = student.FirstName,
                LastName = student.LastName,
                Phone = student.Phone
            };

            var paymentKey = await _paymob.GetPaymentKeyAsync(
                authToken, paymobOrderId, course.Price, billingData);

            // بناء الـ Payment URL
            var paymentUrl =
                $"https://accept.paymob.com/api/acceptance/iframes/" +
                $"{_paymobOptions.Value.IframeId}?payment_token={paymentKey}";

            return new CheckoutResponseDto
            {
                PaymentId = payment.Id,
                PaymentUrl = paymentUrl
            };
        }

        /// <summary>معالجة الـ Webhook من Paymob</summary>
        public async Task HandleWebhookAsync(Dictionary<string, string> data, string hmac)
        {
            if (!_paymob.VerifyHmac(data, hmac))
                throw new BadRequestException("HMAC غير صحيح");

            var paymobOrderId = data.GetValueOrDefault("order");
            var transactionId = data.GetValueOrDefault("id");
            var success = data.GetValueOrDefault("success");
            var pending = data.GetValueOrDefault("pending");

            if (string.IsNullOrEmpty(paymobOrderId))
                throw new BadRequestException("بيانات الـ Webhook غير مكتملة");

            var payment = await _uow.Payments.GetByPaymobOrderIdAsync(paymobOrderId)
                ?? throw new NotFoundException("لم يتم العثور على عملية الدفع");

            if (success == "true" && pending == "false")
            {
                payment.MarkAsPaid(transactionId!);
                await _uow.SaveChangesAsync();

                await _enrollmentService.EnrollPaidAsync(
                    payment.StudentId, payment.CourseId);

                // ✅ بنجيب الـ student بعد ما عندنا payment.StudentId
                var student = await _uow.Users.GetByIdAsync(payment.StudentId)
                    ?? throw new NotFoundException("Student", payment.StudentId);

                // ✅ بنجيب الـ course بعد ما عندنا payment.CourseId
                var course = await _uow.Courses.GetByIdAsync(payment.CourseId)
                    ?? throw new NotFoundException("Course", payment.CourseId);

                await _notificationService.NotifyUponPurchaseOfCourse(
                    student.Email, student.FullName, course.Title);
            }
            else if (success == "false")
            {
                payment.MarkAsFailed();
                await _uow.SaveChangesAsync();
            }
        }

        /// <summary>جلب كل مدفوعات الطالب</summary>
        public async Task<IReadOnlyList<PaymentDto>> GetMyPaymentsAsync(
            int studentId, int page = 1, int pageSize = 20)
        {
            var payments = await _uow.Payments.GetByStudentAsync(studentId, page, pageSize);

            return payments.Select(p => new PaymentDto
            {
                Id = p.Id,
                CourseId = p.CourseId,
                CourseTitle = p.Course.Title,
                Amount = p.Amount,
                Status = p.Status.ToString(),
                CreatedAt = p.CreatedAt,
                PaidAt = p.PaidAt
            }).ToList();
        }
    }
}