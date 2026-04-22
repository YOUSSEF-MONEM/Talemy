using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.InterfacesToExternalServices
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
