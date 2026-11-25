<<<<<<< Updated upstream
﻿
using KafalaHub.Core.DTOs.Auth;
=======
﻿using KafalaHub.Core.DTOs.Auth;
>>>>>>> Stashed changes
using KafalaHub.Core.Entities;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Security;
using KafalaHub.Core.Service;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.infra.Service
{
    public class AuthService (IPasswordHasher hasher, IUserRepository users, IRoleRepository roles) : IAuthService
    {
        public async Task<UserDto>RegisterAsync(RegisterRequestDto request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            if (await users.EmailExistsAsync(email))
                throw new ConflictException("Email is already registered.");

            var role = await roles.GetByNameAsync("Sponsor")
                ?? throw new NotFoundException("Sponsor role not found.");

            var user = new User 
            {
                FullName = request.FullName.Trim(),
                Email = email,
                PhoneNumber = request.PhoneNumber.Trim(),
                PasswordHash = hasher.Hash(request.Password),
                RoleId = role.Id
            };
            await users.AddAsync(user);
            return new UserDto(user.Id, user.FullName, user.Email, role.Name);
        }
    }
}
