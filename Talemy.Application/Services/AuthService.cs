using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Application.DTOs.Auth;
using Talemy.Application.InterfacesServices;
using Talemy.Application.InterfacesToExternalServices;
using Talemy.Core;
using Talemy.Core.Entities;
using Talemy.Core.Exceptions;

namespace Talemy.Application.Services
{
    public class AuthService(
        IUnitOfWork _unitOfWork,
        IJwtTokenGenerator _jwtTokenGenerator,
        INotificationService _notificationService

        ) : IAuthService
    {
        public async Task<AuthResponseDto> Register(RegisterUserDto registerUserDto)
        {
            // التحقق من الإيميل والتليفون والرقم القومي قبل إنشاء المستخدم
            if (await _unitOfWork.Users.ExistsByNationalIDAsync(registerUserDto.NationalID))
                throw new BadRequestException(" الرقم القومي مسجل بالفعل");

            if (await _unitOfWork.Users.ExistsByPhoneAsync(registerUserDto.PhoneNumber))
                throw new BadRequestException("رقم التليفون مسجل بالفعل");

            if (await _unitOfWork.Users.ExistsByEmailAsync(registerUserDto.Email))
                throw new BadRequestException("البريد الإلكتروني مسجل بالفعل");

            // إنشاء الـ Address
            var address = Address.Create(
                registerUserDto.Governorate,
                registerUserDto.City,
                registerUserDto.NeighborhoodOrVillage
            );

            // ✅ FIX: BirthDate بتيجي من الـ DTO مش من DateTime.Now
            var user = User.Create(
                registerUserDto.FirstName,
                registerUserDto.LastName,
                registerUserDto.NationalID,
                registerUserDto.Email,
                registerUserDto.Password,
                registerUserDto.PhoneNumber,
                registerUserDto.BirthDate,
                address
            );

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync(); // عشان نولد الـ Id قبل الـ Token

            // توليد الـ Tokens
            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);
            var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();

            // ✅ FIX: بنستخدم AddRefreshToken بدل .Add() المباشر
            user.AddRefreshToken(refreshToken);
            await _unitOfWork.SaveChangesAsync();
            await _notificationService.WelcomeNotificationUponRegester(
                       user.Email, user.FullName);

            return new AuthResponseDto
            {
                Token = accessToken,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiration = refreshToken.ExpiresOn,
                NationalID = user.NationalID,
                FullName = user.FullName
            };
        }

        public async Task<AuthResponseDto> Login(LoginDto loginDto)
        {
            var user = await _unitOfWork.Users.FindUserByNationalIDAsync(loginDto.NationalID);

            // ✅ نفس الـ error للحالتين عشان مش نكشف أي إيميل موجود ولا لأ
            if (user is null || !user.VerifyPassword(loginDto.Password))
                throw new BadRequestException("الرقم القومي أو كلمة المرور غير صحيحة");

            // ✅ CHECK: هل الحساب مفعل؟
            if (!user.IsActive)
                throw new BadRequestException("هذا الحساب موقوف، يرجى التواصل مع الدعم");

            // إلغاء الـ tokens القديمة
            foreach (var oldToken in user.RefreshTokens.Where(t => t.IsActive))
                user.RevokeRefreshToken(oldToken.Token);

            // توليد Tokens جديدة
            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);
            var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();

            user.AddRefreshToken(refreshToken);
            await _unitOfWork.SaveChangesAsync();

            return new AuthResponseDto
            {
                Token = accessToken,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiration = refreshToken.ExpiresOn,
                NationalID = user.NationalID,
                FullName = user.FullName
            };
        }

        public async Task<AuthResponseDto> RefreshToken(string refreshToken)
        {


            var user = await _unitOfWork.Users.FindUserByRefreshTokenAsync(refreshToken);

            if (user is null)
                throw new BadRequestException("الـ Token غير صالح");
            // ✅ لازم تضيفه هنا كمان
            if (!user.IsActive)
                throw new BadRequestException("هذا الحساب موقوف");

            var token = user.RefreshTokens.FirstOrDefault(t => t.Token == refreshToken);

            if (!token!.IsActive)
                throw new BadRequestException("الـ Token منتهي أو محظور");

            // إلغاء الـ token القديم
            user.RevokeRefreshToken(refreshToken);

            // توليد tokens جديدة
            var newAccessToken = _jwtTokenGenerator.GenerateAccessToken(user);
            var newRefreshToken = _jwtTokenGenerator.GenerateRefreshToken();

            user.AddRefreshToken(newRefreshToken);
            await _unitOfWork.SaveChangesAsync();

            return new AuthResponseDto
            {
                Token = newAccessToken,
                RefreshToken = newRefreshToken.Token,
                RefreshTokenExpiration = newRefreshToken.ExpiresOn,
                NationalID = user.NationalID,
                FullName = user.FullName
            };
        }
        public async Task LogoutAsync(string refreshToken)
        {
            // لو مفيش Token في الـ Cookie نرجع على طول
            if (string.IsNullOrWhiteSpace(refreshToken))
                return;

            var user = await _unitOfWork.Users
                .FindUserByRefreshTokenAsync(refreshToken);

            // لو المستخدم مش موجود أو التوكن مش موجود — نرجع بهدوء
            if (user is null) return;

            var token = user.RefreshTokens
                .FirstOrDefault(t => t.Token == refreshToken);

            if (token is null || !token.IsActive) return;

            // إلغاء الـ Token
            user.RevokeRefreshToken(refreshToken);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
