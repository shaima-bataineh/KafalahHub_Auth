using KafalaHub.Core.Exceptions;
using KafalaHub.Core.DTOs.Auth;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Security;
using KafalaHub.Core.Service;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.infra.Service
{
    public class AuthService (AppDbContext db, IPasswordHasher hasher) : IAuthService
    {
        public async Task<UserDto>RegisterAsync(RegisterRequestDto request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            if (await db.Users.AnyAsync(u => u.Email == email))
                throw new ConflictException("Email is already registerd");

            var role = await db.Roles.FirstAsync(r => r.Name == "Sponsor");

            var user = new User 
            {
                FullName = request.FullName.Trim(),
                Email = email,
                PhoneNumber = request.PhoneNumber.Trim(),
                PasswordHash = hasher.Hash(request.Password),
                RoleId = role.Id
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
            return new UserDto(user.Id, user.FullName, user.Email, role.Name);
        }
    }
}
