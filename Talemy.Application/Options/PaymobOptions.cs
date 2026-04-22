using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.Options
{
    public class PaymobOptions
    {
        public string ApiKey { get; set; } = string.Empty;
        public string IntegrationId { get; set; } = string.Empty;
        public string HmacSecret { get; set; } = string.Empty;
        public string IframeId { get; set; } = string.Empty;
    }
}
