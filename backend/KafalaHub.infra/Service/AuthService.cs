
using FluentValidation;
using KafalaHub.Core.DTOs.Auth;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Security;
using KafalaHub.Core.Service;
using KafalaHub.Core.Validators;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace KafalaHub.infra.Service
{
    public class AuthService (IPasswordHasher hasher, IUserRepository users, IRoleRepository roles, ITokenService token, IValidator<RegisterRequestDto> registerValidator,
    IValidator<LoginRequestDto> loginValidator) : IAuthService
    {
        public async Task<UserDto>RegisterAsync(RegisterRequestDto request)
        {
            var validation = await registerValidator.ValidateAsync(request);

            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var email = request.Email.Trim().ToLowerInvariant();

            if (await users.EmailExistsAsync(email))
                throw new ConflictException("Email is already registered.");

            var role = await roles.GetByNameAsync("Sponsor")
                ?? throw new NotFoundException("Sponsor role not found.");

            var user = new User 
            {
                FullName = request.FullName.Trim(),
                Email = email,
                PhoneNumber = PhoneRules.Normalize(request.PhoneNumber),
                PasswordHash = hasher.Hash(request.Password),
                RoleId = role.Id
            };
            await users.AddAsync(user);
            return new UserDto(user.Id, user.FullName, user.Email, role.Name);
        }
        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            var validation = await loginValidator.ValidateAsync(request);

            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var email = request.Email.Trim().ToLowerInvariant();
            var user = await users.GetByEmailAsync(email);

            if (user is null || !hasher.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid email or password.");

            if (!user.IsActive)
                throw new ForbiddenException("This account is deactivated.");

            return token.CreateToken(user);
        }
    }
}
