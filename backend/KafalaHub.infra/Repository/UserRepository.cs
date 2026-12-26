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

        public async Task<User?> GetByIdAsync(int id) =>
            await db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);

        public async Task<bool> ExistsAsync(int id) =>
            await db.Users.AnyAsync(u => u.Id == id);

        public async Task UpdateAsync(User user)
        {
            db.Users.Update(user);
            await db.SaveChangesAsync();
        }

        public async Task<(List<User> Items, int Total)> SearchAsync(string? search, int? roleId, bool? isActive, int page, int pageSize)
        {
            var query = db.Users.AsNoTracking().Include(u => u.Role).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(u => u.FullName.ToLower().Contains(s)
                                      || u.Email.Contains(s)
                                      || u.PhoneNumber.Contains(s));
            }

            if (roleId.HasValue)
                query = query.Where(u => u.RoleId == roleId.Value);

            if (isActive.HasValue)
                query = query.Where(u => u.IsActive == isActive.Value);

            var total = await query.CountAsync();
            var items = await query.OrderBy(u => u.Id)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();
            return (items, total);
        }
    }
}
