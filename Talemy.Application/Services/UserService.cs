using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Application.DTOs.Users;
using Talemy.Application.InterfacesServices;
using Talemy.Application.InterfacesToExternalServices;
using Talemy.Core;
using Talemy.Core.Entities;
using Talemy.Core.Enums;
using Talemy.Core.Exceptions;

namespace Talemy.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;
        private readonly IFileStorageService _fileStorage;
        private readonly INotificationService _notificationService;

        public UserService(IUnitOfWork uow, IFileStorageService fileStorage, INotificationService notificationService)
        {
            _uow = uow;
            _fileStorage = fileStorage;
            _notificationService = notificationService;
        }

        public async Task<UserProfileDto> GetMyProfile(int userId)
        {
            var user = await _uow.Users.GetUserWithDetailsAsync(userId)
                ?? throw new NotFoundException("User", userId);

            return MapToDto(user);
        }

        public async Task<UserProfileDto> GetUserById(int userId)
        {
            var user = await _uow.Users.GetUserWithDetailsAsync(userId)
                ?? throw new NotFoundException("User", userId);

            return MapToDto(user);
        }

        public async Task UpdateProfile(int userId, UpdateProfileDto dto)
        {
            var user = await _uow.Users.GetByIdAsync(userId)
                ?? throw new NotFoundException("User", userId);

            // التحقق من إن الـ Email مش مستخدم من حد تاني
            if (dto.Email.ToLower() != user.Email &&
                await _uow.Users.ExistsByEmailAsync(dto.Email))
                throw new BadRequestException("البريد الإلكتروني مستخدم بالفعل");

            // ✅ Address.Create بدون userId — بالـ Parameters بتاعت Address بتاعتك
            var address = Address.Create(
                governorate: dto.Governorate,
                city: dto.City,
                neighborhoodOrVillage: dto.NeighborhoodOrVillage

            );

            user.Update(dto.FirstName, dto.LastName, dto.NationalID,dto.Email, dto.Phone, dto.BirthDate, address);
            await _uow.SaveChangesAsync();
        }

        public async Task ChangePassword(int userId, ChangePasswordDto dto)
        {
            if (dto.NewPassword != dto.ConfirmNewPassword)
                throw new DomainException("كلمة المرور الجديدة وتأكيدها غير متطابقين");

            var user = await _uow.Users.GetByIdAsync(userId)
                ?? throw new NotFoundException("User", userId);

            user.ChangePassword(dto.CurrentPassword, dto.NewPassword);
            await _uow.SaveChangesAsync();
        }

        public async Task<string> UploadProfileImage(int userId, IFormFile image)
        {
            var user = await _uow.Users.GetByIdAsync(userId)
                ?? throw new NotFoundException("User", userId);

            _fileStorage.DeleteFile(user.ProfileImageUrl);
            var imageUrl = await _fileStorage.SaveFileAsync(image, "uploads/profiles");

            user.SetProfileImage(imageUrl);
            await _uow.SaveChangesAsync();

            return imageUrl;
        }

        public async Task DeleteProfileImage(int userId)
        {
            var user = await _uow.Users.GetByIdAsync(userId)
                ?? throw new NotFoundException("User", userId);

            _fileStorage.DeleteFile(user.ProfileImageUrl);
            user.RemoveProfileImage();
            await _uow.SaveChangesAsync();
        }

        public async Task DeactivateUser(int targetUserId, int adminId)
        {
            var user = await _uow.Users.GetByIdAsync(targetUserId)
                ?? throw new NotFoundException("User", targetUserId);

            if (!user.IsActive)
                throw new DomainException("الحساب موقوف بالفعل");

            user.Deactivate();
            await _uow.SaveChangesAsync();
            await _notificationService.NotifyAsNoActiveUser(
                                                    user.Email, user.FullName);
        }

        public async Task ActivateUser(int targetUserId, int adminId)
        {
            var user = await _uow.Users.GetByIdAsync(targetUserId)
                ?? throw new NotFoundException("User", targetUserId);

            if (user.IsActive)
                throw new DomainException("الحساب مفعل بالفعل");

            user.Activate();
            await _uow.SaveChangesAsync();
        }

        public async Task AddRoleToUserAsync(int targetUserId, Roles role)
        {
            var user = await _uow.Users.GetUserWithDetailsAsync(targetUserId)
                ?? throw new NotFoundException("User", targetUserId);

            user.AddRole(role);
            await _uow.SaveChangesAsync();

            // ✅ إشعار بالـ Role الجديد
            if (role == Roles.Teacher || role == Roles.Guardian)
                await _notificationService.NotifyRoleAssignedAsync(
                    user.Email, user.FullName, role.ToString());
        }

        public async Task RemoveRoleFromUserAsync(int targetUserId, Roles role)
        {
            var user = await _uow.Users.GetUserWithDetailsAsync(targetUserId)
                ?? throw new NotFoundException("User", targetUserId);

            user.RemoveRole(role);
            await _uow.SaveChangesAsync();
        }


        // ══ Mapper ════════════════════════════════════════
        private static UserProfileDto MapToDto(User user) => new()
        {
            Id = user.Id,        // ✅ Id مش UserId — بالـ DTO بتاعتك
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            NationalID = user.NationalID,
            Phone = user.Phone,
            Age = user.Age,
            BirthDate = user.BirthDate,
            Role = user.MyRoles.FirstOrDefault()?.Role.ToString() ?? "Customer",
            CreatedAt = user.CreatedAt
        };
    }
}
