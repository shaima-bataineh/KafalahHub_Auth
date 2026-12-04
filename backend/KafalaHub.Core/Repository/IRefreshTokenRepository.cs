using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Repository
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken?> GetByHashAsync(string tokenHash);
        Task UpdateAsync(RefreshToken token);
        Task RevokeAllForUserAsync(int userId);
    }
}
