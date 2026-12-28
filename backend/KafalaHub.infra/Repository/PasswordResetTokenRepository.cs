using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;

namespace KafalaHub.infra.Repository
{
    public class PasswordResetTokenRepository(AppDbContext db) : IPasswordResetTokenRepository
    {
        public async Task AddAsync(PasswordResetToken token)
        {
            db.PasswordResetTokens.Add(token);
            await db.SaveChangesAsync();
        }

        public async Task<PasswordResetToken?> GetByHashAsync(string tokenHash) =>
            await db.PasswordResetTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        public async Task<bool> TryMarkUsedAsync(int id) =>
            await db.PasswordResetTokens
                .Where(t => t.Id == id && t.UsedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.UsedAt, DateTime.UtcNow)) > 0;

        public async Task InvalidateAllForUserAsync(int userId) =>
            await db.PasswordResetTokens
                .Where(t => t.UserId == userId && t.UsedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.UsedAt, DateTime.UtcNow));
    }
}