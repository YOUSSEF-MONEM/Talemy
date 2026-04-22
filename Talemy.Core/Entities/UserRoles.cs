using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Talemy.Core.Enums;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class UserRoles
    {
        public int UserId { get; private set;  }
        public Roles Role { get; private set; }
        public DateTime AssignedAt { get; private set; }


        // Navigation Property
        public User User { get; private set; } = null!;

        // ══════════════════════════════════════════════════
        //                  Constructors
        // ══════════════════════════════════════════════════
        private UserRoles() { }

        public static UserRoles Create(Roles role)
        {
            var userRoles = new UserRoles();
            userRoles.SetRole(role);
            userRoles.AssignedAt = DateTime.UtcNow;
            return userRoles;
        }
        //               Private Setters
        // ══════════════════════════════════════════════════

        // ✅ FIX: بقت private — مش المفروض حد يغير الـ Role بعد ما اتنشأت
        private void SetRole(Roles role)
        {
            if (!Enum.IsDefined(typeof(Roles), role))
                throw new DomainException("الصلاحية غير صالحة");
            Role = role;
        }
    }
}
