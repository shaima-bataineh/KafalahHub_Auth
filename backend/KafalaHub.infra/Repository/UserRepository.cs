using DalilAcademy.Core.Repository;
using KafalaHub.Core.Entities;
using KafalaHub.infra.Data;
using System;
using System.Collections.Generic;
using System.Text;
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
