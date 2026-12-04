using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Service
{
    public interface IUserService
    {
        Task<PagedResultDto<UserListItemDto>> SearchUsersAsync(UserQueryDto query);
        Task<UserListItemDto> AssignRoleAsync(int adminId, int userId, AssignRoleRequestDto request);
        Task<UserListItemDto> SetActiveAsync(int adminId, int userId, SetUserStatusRequestDto request);
        Task<UserListItemDto> GetUserByIdAsync(int userId);
        Task<UserProfileDto> GetProfileAsync(int userId);
        Task<UserProfileDto> UpdateProfileAsync(int userId, UpdateProfileRequestDto request);
        Task<UserListItemDto> CreateUserAsync(CreateUserRequestDto request);
        Task ChangePasswordAsync(int userId, ChangePasswordRequestDto request);
    }
}
