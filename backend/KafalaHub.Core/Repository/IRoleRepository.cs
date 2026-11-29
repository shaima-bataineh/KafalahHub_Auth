using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Repository
{
    public interface IRoleRepository
    {
        Task<Role?> GetByNameAsync(string name);
        Task<List<Role>> GetAllAsync();
    }
}
