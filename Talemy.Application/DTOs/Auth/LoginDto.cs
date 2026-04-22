using System;
using System.Collections.Generic;
using System.Text;

namespace Talemy.Application.DTOs.Auth
{
    public class LoginDto
    {
        public string NationalID { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
