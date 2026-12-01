using KafalaHub.Core.DTOs.Users;
using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Mappings
{
    public static class UserMappings
    {
        public static UserListItemDto ToListItemDto(this User user) =>
            new(user.Id, user.FullName, user.Email, user.PhoneNumber,
                user.Role.Name, user.IsActive, user.CreatedAt);

        public static UserProfileDto ToProfileDto(this User user) =>
            new(user.Id, user.FullName, user.Email, user.PhoneNumber,
                user.Role.Name, user.CreatedAt);
    }
}
