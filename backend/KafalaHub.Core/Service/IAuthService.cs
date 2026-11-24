using KafalaHub.Core.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Service
{
    public interface IAuthService
    {
        Task<UserDto>RegisterAsync(RegisterRequestDto request);
    }
}
