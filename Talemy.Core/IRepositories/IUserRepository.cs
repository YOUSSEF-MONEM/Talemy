using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.Entities;

namespace Talemy.Core.IRepositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User?> GetUserWithDetailsAsync(int userId);
        Task<bool> ExistsByNationalIDAsync(string nationalID);
        Task<bool> ExistsByPhoneAsync(string phone);
        Task<User?> FindUserByNationalIDAsync(string nationalID);
        Task<User?> FindUserByRefreshTokenAsync(string refreshToken);
        Task<bool> ExistsByEmailAsync(string email);
        Task<User?> FindUserByEmailAsync(string email);

        Task<User?> FindUserByPhoneAsync(string phone);
    }
}
