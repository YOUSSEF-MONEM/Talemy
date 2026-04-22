using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Payment
{
    public class CheckoutResponseDto
    {
        public int PaymentId { get; set; }
        public string PaymentUrl { get; set; } = string.Empty;
    }
}
