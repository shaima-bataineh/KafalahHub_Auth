using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Repository
{
    public interface IUserRepository
    {
        Task<bool> EmailExistsAsync(string email);
        Task AddAsync(User user);

        Task<User?> GetByEmailAsync(string email);

        Task<User?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task UpdateAsync(User user);
        Task<(List<User> Items, int Total)> SearchAsync(string? search, int? roleId, bool? isActive, int page, int pageSize);
    }
}
