using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace KafalaHub.infra.Repository
{
    public class RoleRepository(AppDbContext db) : IRoleRepository
    {

        public async Task<Roles?> GetByNameAsync(string name) =>
            await db.Roles.FirstOrDefaultAsync(r => r.Name == name);

        public async Task<List<Roles>> GetAllAsync() =>
            await db.Roles.AsNoTracking().OrderBy(r => r.Id).ToListAsync();
    }
}
