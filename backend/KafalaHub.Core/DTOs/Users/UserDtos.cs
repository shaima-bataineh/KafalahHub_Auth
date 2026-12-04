using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.DTOs.Users
{
    public record UserListItemDto(int Id, string FullName, string Email, string PhoneNumber, string Role, bool IsActive, DateTime CreatedAt);
    public record AssignRoleRequestDto(string Role);
    public record SetUserStatusRequestDto(bool IsActive);
    public record UpdateProfileRequestDto(string? FullName, string? PhoneNumber);
    public record UserProfileDto(int Id, string FullName, string Email, string PhoneNumber, string Role, DateTime CreatedAt);
    public record CreateUserRequestDto(string FullName, string Email, string PhoneNumber, string Password, string Role);
    public record ChangePasswordRequestDto(string CurrentPassword, string NewPassword);

    public class UserQueryDto
    {
        public string? Search { get; set; }
        public int? RoleId { get; set; }
        public bool? IsActive { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
