using KafalaHub.Core.DTOs.Auth;
using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Security
{
    public interface ITokenService
    {
        LoginResponseDto CreateToken(User user);
        string GenerateRefreshToken();
        string HashToken(string token);
    }
}
