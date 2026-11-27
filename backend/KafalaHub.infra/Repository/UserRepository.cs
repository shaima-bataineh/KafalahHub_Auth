using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;
namespace KafalaHub.infra.Repository
{
    public class UserRepository(AppDbContext db) : IUserRepository
    {


        public async Task<bool> EmailExistsAsync(string email) =>
            await db.Users.AnyAsync(u => u.Email == email);

        public async Task AddAsync(User user)
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        public async Task<User?> GetByEmailAsync(string email) =>
            await db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
    }
}
