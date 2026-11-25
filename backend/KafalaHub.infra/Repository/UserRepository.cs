<<<<<<< Updated upstream
﻿using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
=======
﻿using KafalaHub.Core.Repository;
using KafalaHub.Core.Entities;
>>>>>>> Stashed changes
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;
namespace KafalaHub.infra.Repository
{
    public class UserRepository(AppDbContext db) : IUserRepository
    {


        public Task<bool> EmailExistsAsync(string email) =>
            db.Users.AnyAsync(u => u.Email == email);

        public async Task AddAsync(User user)
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }
    }
}
