using KafalaHub.Core.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Service
{
    public interface IAuthService
    {
        Task<UserDto> RegisterAsync(RegisterRequestDto request);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
        Task<LoginResponseDto> RefreshAsync(RefreshRequestDto request);
        Task LogoutAsync(RefreshRequestDto request);
        Task ForgotPasswordAsync(ForgotPasswordRequestDto request);
        Task ResetPasswordAsync(ResetPasswordRequestDto request);
    }
}
