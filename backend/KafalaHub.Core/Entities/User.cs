using System;
using System.Collections.Generic;
using System.Text;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public Roles Role { get; set; } = null!;
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
