using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiration { get; set; }
        public string NationalID { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }
}
