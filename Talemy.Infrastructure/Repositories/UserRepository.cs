using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.Entities;
using Talemy.Core.IRepositories;

namespace Talemy.Infrastructure.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(TalemyDbContext context) : base(context) { }

        // ══════════════════════════════════════════════════
        //                    Queries
        // ══════════════════════════════════════════════════

        // بيجيب الـ User مع الـ Roles والـ RefreshTokens
        public async Task<User?> GetUserWithDetailsAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.MyRoles)
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }



        public async Task<bool> ExistsByPhoneAsync(string phone)
        {
            return await _context.Users
                .AnyAsync(u => u.Phone == phone);
        }



        // بيجيب الـ User مع الـ RefreshTokens عشان نعمل Revoke أو Refresh
        public async Task<User?> FindUserByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Users
                .Include(u => u.MyRoles)
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.RefreshTokens
                    .Any(t => t.Token == refreshToken));
        }

        public async Task<User?> FindUserByPhoneAsync(string phone)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Phone == phone);
        }
        public async Task<bool> ExistsByNationalIDAsync(string nationalID)
        {
            return await _context.Users
                .AnyAsync(u => u.NationalID == nationalID);
        }



        public async Task<User?> FindUserByNationalIDAsync(string nationalID)
        {
            return await _context.Users
                .Include(u => u.MyRoles)
                .FirstOrDefaultAsync(u => u.NationalID == nationalID);
        }

        /// <summary>التحقق من وجود Email مسجل بالفعل</summary>
        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email.ToLowerInvariant());
        }

        /// <summary>جلب User بالـ Email</summary>
        public async Task<User?> FindUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.MyRoles)
                .FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant());
        }
    }
}
