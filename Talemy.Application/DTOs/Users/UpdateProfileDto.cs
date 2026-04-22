using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Users
{
    public class UpdateProfileDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string NationalID { get; private set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateOnly BirthDate { get; private set; }

        // ── Address fields — نفس Parameters الـ Address.Create ──
        public string Governorate { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string NeighborhoodOrVillage { get; set; } = string.Empty; // ✅ موجود في Address بتاعتك
    }
}
