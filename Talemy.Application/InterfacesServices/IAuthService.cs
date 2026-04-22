using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Application.DTOs.Auth;

namespace Talemy.Application.InterfacesServices
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Register(RegisterUserDto registerUserDto);
        Task<AuthResponseDto> Login(LoginDto loginDto);
        Task<AuthResponseDto> RefreshToken(string refreshToken);
        Task LogoutAsync(string refreshToken);
    }
}
