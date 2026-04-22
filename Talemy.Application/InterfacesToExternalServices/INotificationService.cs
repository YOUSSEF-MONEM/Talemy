using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.InterfacesToExternalServices
{
    public interface INotificationService
    {
        Task WelcomeNotificationUponRegester(string email, string fullName);
        Task NotifyAsNoActiveUser(string email, string fullName);
        Task NotifyUponPurchaseOfCourse(string email, string fullName, string courseName);
        Task NotifyRoleAssignedAsync(string email, string fullName, string roleName);

    }
}
