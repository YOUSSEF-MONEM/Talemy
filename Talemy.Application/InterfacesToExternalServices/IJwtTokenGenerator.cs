using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.Entities;

namespace Talemy.Application.InterfacesToExternalServices
{
    public interface IJwtTokenGenerator
    {
        string GenerateAccessToken(User user);
        RefreshToken GenerateRefreshToken();
    }
}
