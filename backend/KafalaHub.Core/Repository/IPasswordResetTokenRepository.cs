using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Repository
{
    public interface IPasswordResetTokenRepository
    {
        Task AddAsync(PasswordResetToken token);
        Task<PasswordResetToken?> GetByHashAsync(string tokenHash);
        Task<bool> TryMarkUsedAsync(int id);
        Task InvalidateAllForUserAsync(int userId);
    }
}