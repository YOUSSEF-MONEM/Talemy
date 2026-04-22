using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Application.DTOs.Users;
using Talemy.Core.Enums;

namespace Talemy.Application.InterfacesServices
{
    public interface IUserService
    {
        // لصاحب الحساب نفسه
        Task<UserProfileDto> GetMyProfile(int userId);
        Task UpdateProfile(int userId, UpdateProfileDto dto);
        Task ChangePassword(int userId, ChangePasswordDto dto);
        Task<string> UploadProfileImage(int userId, IFormFile image);
        Task DeleteProfileImage(int userId);

        // للـ Admin
        Task<UserProfileDto> GetUserById(int userId);
        Task DeactivateUser(int targetUserId, int adminId);
        Task ActivateUser(int targetUserId, int adminId);
        Task AddRoleToUserAsync(int targetUserId, Roles role);
        Task RemoveRoleFromUserAsync(int targetUserId, Roles role);
    }
}
