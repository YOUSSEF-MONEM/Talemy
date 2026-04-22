using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Talemy.Core.EntityInterfacesSupport;
using Talemy.Core.Enums;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class User : IEntity
    {
        public int Id { get; private set; }
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; private set; } = string.Empty;
        public string NationalID { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;
        public Address Address { get; private set; } = null!;
        public string? ProfileImageUrl { get; private set; }
        public DateOnly BirthDate { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // ✅ FIX: IsActive حقل مستقل — مش مرتبط بالـ RefreshTokens
        public bool IsActive { get; private set; }

        private readonly List<UserRoles> _myRoles = new();
        public IReadOnlyCollection<UserRoles> MyRoles => _myRoles.AsReadOnly();

        private readonly List<RefreshToken> _refreshTokens = new();
        public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

        //private readonly List<Course>? _courses = new();
        //public IReadOnlyCollection<Course> Courses => _courses.AsReadOnly();

        //private readonly List<ProfessionalTrack>? _professionalTracks = new();
        //public IReadOnlyCollection<ProfessionalTrack> ProfessionalTracks => _professionalTracks.AsReadOnly();





        // ══════════════════════════════════════════════════
        //               Computed Properties
        // ══════════════════════════════════════════════════

        public int Age
        {
            get
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var age = today.Year - BirthDate.Year;
                if (BirthDate > today.AddYears(-age))
                    age--;
                return age;
            }
        }

        // ══════════════════════════════════════════════════
        //                  Constructors
        // ══════════════════════════════════════════════════

        private User() { }

        public static User Create(
            string firstName,
            string lastName,
            string nationalID,
            string email,
            string password,
            string phone,
            DateOnly birthDate,
            Address address)
        {
            var user = new User();

            user.SetFirstName(firstName);
            user.SetLastName(lastName);
            user.SetNationalIdAndBirthDate(nationalID,birthDate);
            user.SetEmail(email);
            user.SetPassword(password);
            user.SetPhone(phone);
            user.SetAddress(address);

            // أول Role دايماً Customer
            var role = UserRoles.Create(Roles.Student);
            user._myRoles.Add(role);

            user.IsActive = true;           // ✅ جديد حساب = مفعل تلقائياً
            user.CreatedAt = DateTime.UtcNow;

            return user;
        }

        // ══════════════════════════════════════════════════
        //                    Methods
        // ══════════════════════════════════════════════════

        public void Update(string firstName, string lastName, string nationalID, string email, string phone, DateOnly birthDate, Address address)
        {
            SetFirstName(firstName);
            SetLastName(lastName);
            SetNationalIdAndBirthDate(nationalID,birthDate);
            SetEmail(email);
            SetPhone(phone);
            SetAddress(address);
            MarkAsUpdated();
        }
        public bool VerifyPassword(string password)
        {
            if (!IsActive)
                throw new DomainException("الحساب غير مفعل");

            if (string.IsNullOrWhiteSpace(password))
                throw new DomainException("الباسورد مطلوب");
            return BCrypt.Net.BCrypt.Verify(password, Password);
        }

        public void ChangePassword(string currentPassword, string newPassword)
        {
            if (!VerifyPassword(currentPassword))
                throw new DomainException("كلمة المرور الحالية غير صحيحة");
            SetPassword(newPassword);
            MarkAsUpdated();
        }
        // ── Activate / Deactivate ─────────────────────────
        // ✅ FIX: منطق صح — IsActive حقل مستقل بيتحكم في حالة الحساب
        public void Activate()
        {

            IsActive = true;
            MarkAsUpdated();
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new DomainException("الحساب موقوف بالفعل");

            IsActive = false;

            // ✅ لما الحساب يتوقف نلغي كل الـ RefreshTokens عشان يتلوجاوت من كل الأجهزة
            foreach (var token in _refreshTokens.Where(t => t.IsActive))
                token.Revoke();

            MarkAsUpdated();
        }

        // ── Roles ─────────────────────────────────────────
        public void AddRole(Roles role)
        {
            if (_myRoles.Any(r => r.Role == role))
                throw new DomainException("هذا المستخدم لديه هذه الصلاحية بالفعل");

            var userRole = UserRoles.Create(role);
            _myRoles.Add(userRole);
            MarkAsUpdated();
        }

        public void RemoveRole(Roles role)
        {
            if (role == Roles.Student)
                throw new DomainException("لا يمكن إزالة صلاحية العميل الأساسية");

            var userRole = _myRoles.FirstOrDefault(r => r.Role == role);
            if (userRole is null)
                throw new DomainException("هذا المستخدم لا يملك هذه الصلاحية");

            _myRoles.Remove(userRole);
            MarkAsUpdated();
        }
        // ── Profile Image ─────────────────────────────────
        public void SetProfileImage(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                ProfileImageUrl = null;
                MarkAsUpdated();
                return;
            }

            ProfileImageUrl = url.Trim();
            MarkAsUpdated();
        }
        public void RemoveProfileImage() => SetProfileImage(null);

        // ── Refresh Tokens ────────────────────────────────
        public void AddRefreshToken(RefreshToken token)
        {
            if (!IsActive)
                throw new DomainException("الحساب غير مفعل");
            ArgumentNullException.ThrowIfNull(token);
            _refreshTokens.Add(token);
        }

        public void RevokeRefreshToken(string token)
        {
            var refreshToken = _refreshTokens.FirstOrDefault(t => t.Token == token);
            if (refreshToken is null)
                throw new DomainException("الـ Token غير موجود");

            refreshToken.Revoke();
        }
        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════

        private void SetFirstName(string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new DomainException("الاسم الأول مطلوب");
            if (firstName.Length > 50)
                throw new DomainException("الاسم الأول لا يتجاوز 50 حرف");
            FirstName = firstName.Trim();
        }

        private void SetLastName(string lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName))
                throw new DomainException("الاسم الأخير مطلوب");
            if (lastName.Length > 50)
                throw new DomainException("الاسم الأخير لا يتجاوز 50 حرف");
            LastName = lastName.Trim();
        }

        private void SetNationalIdAndBirthDate(string nationalID , DateOnly birthDate)
        {
            if (string.IsNullOrWhiteSpace(nationalID))
                throw new DomainException("الرقم القومي مطلوب");

            if (!nationalID.All(char.IsDigit))
                throw new DomainException("الرقم القومي يجب أن يحتوي على أرقام فقط");

            if (nationalID.Length != 14)
                throw new DomainException("الرقم القومي غير صحيح");

            var today = DateOnly.FromDateTime(DateTime.Today);

            if (birthDate >= today)
                throw new DomainException("تاريخ الميلاد غير صحيح");

            var age = today.Year - birthDate.Year;
            if (birthDate > today.AddYears(-age)) age--;

            if (age < 6)
                throw new DomainException("يجب أن يكون عمرك 6 سنة على الأقل");
            if (age > 110)
                throw new DomainException("تاريخ الميلاد غير صحيح");
            //////////////////////////////////////////////////////////////

            var century = int.Parse(nationalID.Substring(0, 1));
            var year = int.Parse(nationalID.Substring(1, 2));
            var month = int.Parse(nationalID.Substring(3, 2));
            var day = int.Parse(nationalID.Substring(5, 2));

            int fullYear = century switch
            {
                2 => 1900 + year,
                3 => 2000 + year,
                _ => throw new DomainException("الرقم القومي غير صحيح")
            };

            DateOnly extractedDate;

            try
            {
                extractedDate = new DateOnly(fullYear, month, day);
            }
            catch
            {
                throw new DomainException("الرقم القومي يحتوي على تاريخ غير صالح");
            }

            if (extractedDate != birthDate)
                throw new DomainException("تاريخ الميلاد لا يتطابق مع الرقم القومي");

            //////////////////////////////////////////////////////////////


            NationalID = nationalID;
            BirthDate = birthDate;
        }

        // أضف الـ Private Setter
        private void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("البريد الإلكتروني مطلوب");

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new DomainException("صيغة البريد الإلكتروني غير صحيحة");

            if (email.Length > 200)
                throw new DomainException("البريد الإلكتروني لا يتجاوز 200 حرف");

            Email = email.Trim().ToLowerInvariant();
        }

        private void SetPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new DomainException("الباسورد مطلوب");
            if (password.Length < 8)
                throw new DomainException("الباسورد لازم يكون 8 أحرف على الأقل");
            Password = BCrypt.Net.BCrypt.HashPassword(password);
        }


        private void SetPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                throw new DomainException("رقم الهاتف مطلوب");
            if (phone.Length != 11)
                throw new DomainException("رقم الهاتف يجب أن يكون 11 رقم");
            var validPrefixes = new[] { "010", "011", "012", "015" };
            if (!validPrefixes.Any(p => phone.StartsWith(p)))
                throw new DomainException("رقم الهاتف لازم يبدأ بـ 010 أو 011 أو 012 أو 015");
            if (!phone.All(char.IsDigit))
                throw new DomainException("رقم الهاتف يجب أن يحتوي على أرقام فقط");
            Phone = phone;
        }


        private void SetAddress(Address address)
        {
            ArgumentNullException.ThrowIfNull(address);
            Address = address;
        }

        private void MarkAsUpdated() => UpdatedAt = DateTime.UtcNow;


    }
}
