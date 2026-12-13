using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Repository
{
    public interface IRoleRepository
    {
        Task<Roles?> GetByNameAsync(string name);
        Task<List<Roles>> GetAllAsync();
    }
}
