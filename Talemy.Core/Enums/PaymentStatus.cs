using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Core.Enums
{
    public enum PaymentStatus
    {
        Pending = 1,  // في انتظار الدفع
        Paid = 2,  // تم الدفع
        Failed = 3   // فشل الدفع
    }
}
