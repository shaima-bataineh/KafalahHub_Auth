
using FluentValidation;
using Hangfire;
using KafalaHub.Core.DTOs.Auth;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Security;
using KafalaHub.Core.Service;
using KafalaHub.Core.Validators;
using KafalaHub.infra.Data;
using KafalaHub.infra.Security;
using KafalaHub.infra.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace KafalaHub.infra.Service
{
    public class AuthService(IPasswordHasher hasher, IUserRepository users, IRoleRepository roles, ITokenService token, IValidator<RegisterRequestDto> registerValidator,
    IValidator<LoginRequestDto> loginValidator, IRefreshTokenRepository refreshTokens, IOptions<JwtSettings> jwtOptions, IValidator<RefreshRequestDto> refreshValidator,
    IPasswordResetTokenRepository resetTokens, IOptions<FrontendSettings> frontendOptions,
    IValidator<ForgotPasswordRequestDto> forgotValidator, IValidator<ResetPasswordRequestDto> resetValidator) : IAuthService
    {
        private const int ResetTokenMinutes = 15;

        public async Task<UserDto> RegisterAsync(RegisterRequestDto request)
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

            return await IssueTokensAsync(user);
        }
        private async Task<LoginResponseDto> IssueTokensAsync(User user)
        {
            var access = token.CreateToken(user);
            var raw = token.GenerateRefreshToken();

            await refreshTokens.AddAsync(new RefreshToken
            {
                UserId = user.Id,
                TokenHash = token.HashToken(raw),
                ExpiresAt = DateTime.UtcNow.AddDays(jwtOptions.Value.RefreshTokenDays)
            });

            return access with { RefreshToken = raw };
        }

        public async Task<LoginResponseDto> RefreshAsync(RefreshRequestDto request)
        {
            await refreshValidator.ValidateAndThrowAsync(request);

            var stored = await refreshTokens.GetByHashAsync(token.HashToken(request.RefreshToken))
                ?? throw new UnauthorizedAccessException("Invalid refresh token.");

            if (stored.RevokedAt is not null)
            {
                // an already-used token came back: possible theft, so end every session
                await refreshTokens.RevokeAllForUserAsync(stored.UserId);
                throw new UnauthorizedAccessException("Invalid refresh token.");
            }

            if (stored.ExpiresAt <= DateTime.UtcNow)
                throw new UnauthorizedAccessException("Refresh token expired.");

            if (!stored.User.IsActive)
                throw new ForbiddenException("This account is deactivated.");

            stored.RevokedAt = DateTime.UtcNow;
            await refreshTokens.UpdateAsync(stored);

            return await IssueTokensAsync(stored.User);
        }

        public async Task LogoutAsync(RefreshRequestDto request)
        {
            await refreshValidator.ValidateAndThrowAsync(request);

            var stored = await refreshTokens.GetByHashAsync(token.HashToken(request.RefreshToken));
            if (stored is null || stored.RevokedAt is not null) return;

            stored.RevokedAt = DateTime.UtcNow;
            await refreshTokens.UpdateAsync(stored);
        }

        public async Task ForgotPasswordAsync(ForgotPasswordRequestDto request)
        {
            await forgotValidator.ValidateAndThrowAsync(request);

            var email = request.Email.Trim().ToLowerInvariant();
            var user = await users.GetByEmailAsync(email);

            // Unknown or deactivated email: do nothing, so the response never reveals who has an account.
            if (user is null || !user.IsActive) return;

            // A new request cancels the older links.
            await resetTokens.InvalidateAllForUserAsync(user.Id);

            var raw = token.GenerateRefreshToken();
            await resetTokens.AddAsync(new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = token.HashToken(raw),
                ExpiresAt = DateTime.UtcNow.AddMinutes(ResetTokenMinutes)
            });

            var link = $"{frontendOptions.Value.BaseUrl.TrimEnd('/')}/reset-password?token={Uri.EscapeDataString(raw)}";
            var to = user.Email;
            var emailBody = $@"
            <h2>Reset your password</h2>
            <p>Hello {user.FullName},</p>
            <p>We received a request to reset your KafalaHub password.</p>
            <p><a href=""{link}"">Choose a new password</a></p>
            <p>This link expires in {ResetTokenMinutes} minutes and can be used once.</p>
            <p>If you did not ask for this, you can ignore this email.</p>";

            BackgroundJob.Enqueue<IEmailService>(
                service => service.SendEmailAsync(to, "Reset your KafalaHub password", emailBody));
        }

        public async Task ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            await resetValidator.ValidateAndThrowAsync(request);

            const string invalidLink = "This reset link is invalid or has expired.";

            var stored = await resetTokens.GetByHashAsync(token.HashToken(request.Token));

            if (stored is null || stored.UsedAt is not null
                || stored.ExpiresAt <= DateTime.UtcNow || !stored.User.IsActive)
                throw new ArgumentException(invalidLink);

            // Single use: only the first request gets to claim the token.
            if (!await resetTokens.TryMarkUsedAsync(stored.Id))
                throw new ArgumentException(invalidLink);

            var user = stored.User;
            user.PasswordHash = hasher.Hash(request.NewPassword);
            await users.UpdateAsync(user);

            await refreshTokens.RevokeAllForUserAsync(user.Id);
        }
    }
}