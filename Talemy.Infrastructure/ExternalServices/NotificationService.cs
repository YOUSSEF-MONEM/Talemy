using Microsoft.Extensions.Logging;
using Talemy.Application.InterfacesToExternalServices;

namespace Talemy.Infrastructure.ExternalServices
{
    public class NotificationService : INotificationService
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<NotificationService> _logger;

        private const string StorePhone = "01234567890";
        private const string StoreWebsite = "https://talemy.com";
        private const string StoreName = "Talemy";

        public NotificationService(
            IEmailService emailService,
            ILogger<NotificationService> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        // ══════════════════════════════════════════════════
        //  مرحباً بك عند التسجيل
        // ══════════════════════════════════════════════════
        public Task WelcomeNotificationUponRegester(string email, string fullName)
        {
            var subject = $"مرحباً بك في {StoreName} 🎉";

            var body = $@"
            <div dir='rtl' style='font-family:Arial,sans-serif;max-width:600px;margin:auto;padding:24px;border:1px solid #eee;border-radius:8px'>
                <h2 style='color:#4F46E5'>أهلاً {fullName} 👋</h2>
                <p style='font-size:16px;color:#333'>
                    يسعدنا انضمامك لمنصة <strong>{StoreName}</strong> —
                    منصتك التعليمية لتطوير مهاراتك واكتساب معرفة جديدة.
                </p>
                <p style='font-size:15px;color:#555'>
                    يمكنك الآن تصفح الكورسات والمسارات التدريبية والبدء في رحلتك التعليمية.
                </p>
                <a href='{StoreWebsite}'
                   style='display:inline-block;margin-top:16px;padding:12px 24px;
                          background:#4F46E5;color:#fff;border-radius:6px;
                          text-decoration:none;font-size:15px'>
                    ابدأ التعلم الآن
                </a>
                {BuildContactSection()}
            </div>";

            return SendSafeAsync(email, subject, body,
                nameof(WelcomeNotificationUponRegester));
        }

        // ══════════════════════════════════════════════════
        //  إشعار إيقاف الحساب
        // ══════════════════════════════════════════════════
        public Task NotifyAsNoActiveUser(string email, string fullName)
        {
            var subject = $"إشعار بإيقاف حسابك في {StoreName}";

            var body = $@"
            <div dir='rtl' style='font-family:Arial,sans-serif;max-width:600px;margin:auto;padding:24px;border:1px solid #eee;border-radius:8px'>
                <h2 style='color:#DC2626'>إشعار هام</h2>
                <p style='font-size:16px;color:#333'>
                    عزيزي <strong>{fullName}</strong>،
                </p>
                <p style='font-size:15px;color:#555'>
                    نود إعلامك بأنه تم إيقاف حسابك على منصة <strong>{StoreName}</strong>
                    مؤقتاً. إذا كنت تعتقد أن هذا خطأ أو تريد معرفة السبب،
                    يرجى التواصل معنا.
                </p>
                {BuildContactSection()}
            </div>";

            return SendSafeAsync(email, subject, body,
                nameof(NotifyAsNoActiveUser));
        }

        // ══════════════════════════════════════════════════
        //  إشعار عند شراء كورس
        // ══════════════════════════════════════════════════
        public Task NotifyUponPurchaseOfCourse(
            string email, string fullName, string courseName)
        {
            var subject = $"تم تفعيل اشتراكك في كورس {courseName} ✅";

            var body = $@"
            <div dir='rtl' style='font-family:Arial,sans-serif;max-width:600px;margin:auto;padding:24px;border:1px solid #eee;border-radius:8px'>
                <h2 style='color:#16A34A'>تم الاشتراك بنجاح 🎉</h2>
                <p style='font-size:16px;color:#333'>
                    مبروك <strong>{fullName}</strong>!
                </p>
                <p style='font-size:15px;color:#555'>
                    تم تفعيل اشتراكك في كورس
                    <strong style='color:#4F46E5'>{courseName}</strong>
                    بنجاح. يمكنك الآن الوصول لجميع محاضرات الكورس.
                </p>
                <a href='{StoreWebsite}'
                   style='display:inline-block;margin-top:16px;padding:12px 24px;
                          background:#16A34A;color:#fff;border-radius:6px;
                          text-decoration:none;font-size:15px'>
                    ابدأ الكورس الآن
                </a>
                {BuildContactSection()}
            </div>";

            return SendSafeAsync(email, subject, body,
                nameof(NotifyUponPurchaseOfCourse));
        }
        public Task NotifyRoleAssignedAsync(string email, string fullName, string roleName)
        {
            var roleDisplay = roleName switch
            {
                "Teacher" => "مدرس 👨‍🏫",
                "Guardian" => "واصي 👨‍👧",
                _ => roleName
            };

            var subject = $"تم تعيينك كـ {roleDisplay} في {StoreName}";

            var body = $@"
    <div dir='rtl' style='font-family:Arial,sans-serif;max-width:600px;
                          margin:auto;padding:24px;border:1px solid #eee;border-radius:8px'>
        <h2 style='color:#4F46E5'>مبروك {fullName} 🎉</h2>
        <p style='font-size:16px;color:#333'>
            يسعدنا إعلامك بأنه تم تعيينك بصلاحية
            <strong style='color:#4F46E5'>{roleDisplay}</strong>
            على منصة <strong>{StoreName}</strong>.
        </p>
        <p style='font-size:15px;color:#555'>
            يمكنك الآن تسجيل الدخول والاستفادة من الصلاحيات الجديدة.
        </p>
        <a href='{StoreWebsite}'
           style='display:inline-block;margin-top:16px;padding:12px 24px;
                  background:#4F46E5;color:#fff;border-radius:6px;
                  text-decoration:none;font-size:15px'>
            تسجيل الدخول
        </a>
        {BuildContactSection()}
    </div>";

            return SendSafeAsync(email, subject, body, nameof(NotifyRoleAssignedAsync));
        }

        // ══════════════════════════════════════════════════
        //  Private Helpers
        // ══════════════════════════════════════════════════

        private static string BuildContactSection() => $@"
            <hr style='margin:24px 0;border:none;border-top:1px solid #eee'/>
            <p style='font-size:13px;color:#888;margin:0'>
                للتواصل معنا:
                <a href='tel:{StorePhone}' style='color:#4F46E5'>{StorePhone}</a>
                &nbsp;|&nbsp;
                <a href='{StoreWebsite}' style='color:#4F46E5'>{StoreWebsite}</a>
            </p>";

        // ✅ فشل الإيميل ميوقفش الـ Request
        private async Task SendSafeAsync(
            string email, string subject, string body, string methodName)
        {
            try
            {
                await _emailService.SendEmailAsync(email, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "فشل إرسال الإشعار [{Method}] إلى {Email}",
                    methodName, email);
            }
        }
    }
}