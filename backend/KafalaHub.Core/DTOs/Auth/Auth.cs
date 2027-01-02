using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.DTOs.Auth
{

        public record RegisterRequestDto(string FullName, string Email, string PhoneNumber, string Password);
        public record LoginRequestDto(string Email, string Password);
        public record LoginResponseDto(string Token, DateTime ExpiresAt, string Role, string RefreshToken = "");
        public record RefreshRequestDto(string RefreshToken);
        public record UserDto(int Id, string FullName, string Email, string Role);
        public record ForgotPasswordRequestDto(string Email);
        public record ResetPasswordRequestDto(string Token, string NewPassword, string ConfirmPassword);

}
