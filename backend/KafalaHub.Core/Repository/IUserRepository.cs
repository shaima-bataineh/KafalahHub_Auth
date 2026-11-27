using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Repository
{
    public interface IUserRepository
    {
        Task<bool> EmailExistsAsync(string email);
        Task AddAsync(User user);

        Task<User?> GetByEmailAsync(string email);
    }
}
