using KafalaHub.Core.DTOs.Roles;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Service
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllAsync();

    }
}
