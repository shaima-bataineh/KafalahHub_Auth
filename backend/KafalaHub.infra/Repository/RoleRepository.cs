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

        public Task<Role?> GetByNameAsync(string name) =>
            db.Roles.FirstOrDefaultAsync(r => r.Name == name);
    }
}
