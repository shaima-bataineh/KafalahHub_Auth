using KafalaHub.Core.DTOs.Roles;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.infra.Service
{
    public class RoleService(IRoleRepository roles) : IRoleService
    {
        public async Task<List<RoleDto>> GetAllAsync() =>
            (await roles.GetAllAsync()).Select(r => new RoleDto(r.Id, r.Name)).ToList();
    }
}
