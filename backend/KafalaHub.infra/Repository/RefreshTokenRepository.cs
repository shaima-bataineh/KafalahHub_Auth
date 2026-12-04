using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.infra.Repository
{
    public class RefreshTokenRepository(AppDbContext db) : IRefreshTokenRepository
    {
        public async Task AddAsync(RefreshToken token)
        {
            db.RefreshTokens.Add(token);
            await db.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetByHashAsync(string tokenHash) =>
            await db.RefreshTokens
                .Include(t => t.User).ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        public async Task UpdateAsync(RefreshToken token)
        {
            db.RefreshTokens.Update(token);
            await db.SaveChangesAsync();
        }

        public async Task RevokeAllForUserAsync(int userId) =>
            await db.RefreshTokens
                .Where(t => t.UserId == userId && t.RevokedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, DateTime.UtcNow));
    }
}
