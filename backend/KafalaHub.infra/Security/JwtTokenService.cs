using KafalaHub.Core.DTOs.Auth;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace KafalaHub.infra.Security
{
    public class JwtTokenService(IOptions<JwtSettings> options) : ITokenService
    {
        public LoginResponseDto CreateToken(User user) 
        {
            var jwt = options.Value;
            var expiresAt = DateTime.UtcNow.AddMinutes(jwt.ExpiryMinutes);
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = jwt.Issuer,
                Audience = jwt.Audience,
                Expires = expiresAt,
                Subject = new ClaimsIdentity(
            [ new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
              new Claim(ClaimTypes.Email, user.Email),
              new Claim(ClaimTypes.Role, user.Role.Name)
            ]),
                SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            SecurityAlgorithms.HmacSha256)
            };
            return new LoginResponseDto (new JsonWebTokenHandler().CreateToken(descriptor), expiresAt, user.Role.Name);
        }
        public string GenerateRefreshToken() =>
            Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        public string HashToken(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
