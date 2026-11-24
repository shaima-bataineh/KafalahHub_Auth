using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.DTOs.Auth
{
    
        public record RegisterRequestDto(string FullName, string Email, string PhoneNumber, string Password);
        public record LoginRequestDto(string Email, string Password);
        public record LoginResponseDto(string Token, DateTime ExpiresAt);
        public record UserDto(int Id, string FullName, string Email, string Role);

}
