using FluentValidation;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.DTOs.Users;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace KafalaHub.infra.Service
{
    public class UserService(
    IUserRepository users,
    IRoleRepository roles,
    IValidator<AssignRoleRequestDto> assignRoleValidator, IValidator<UpdateProfileRequestDto> updateProfileValidator) : IUserService
    {
        private const int DefaultPageSize = 10;
        private const int MaxPageSize = 50;

        public async Task<PagedResultDto<UserListItemDto>> SearchUsersAsync(UserQueryDto query)
        {
            var page = Math.Max(query.Page, 1);
            var pageSize = query.PageSize < 1 ? DefaultPageSize : Math.Min(query.PageSize, MaxPageSize);

            var (items, totalCount) = await users.SearchAsync(
                query.Search, query.RoleId, query.IsActive, page, pageSize);

            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PagedResultDto<UserListItemDto>(
                items.Select(u => u.ToListItemDto()).ToList(),
                page,
                pageSize,
                totalCount,
                totalPages,
                HasPreviousPage: page > 1,
                HasNextPage: page < totalPages);
        }

        public async Task<UserListItemDto> AssignRoleAsync(int adminId, int userId, AssignRoleRequestDto request)
        {
            await assignRoleValidator.ValidateAndThrowAsync(request);

            if (adminId == userId)
                throw new ArgumentException("You cannot change your own role.");

            var user = await GetUserOrThrowAsync(userId);
            var role = await roles.GetByNameAsync(request.Role.Trim())
                ?? throw new ArgumentException($"Role '{request.Role}' does not exist.");

            user.RoleId = role.Id;
            user.Role = role;
            await users.UpdateAsync(user);

            return user.ToListItemDto();
        }

        public async Task<UserListItemDto> SetActiveAsync(int adminId, int userId, SetUserStatusRequestDto request)
        {
            if (adminId == userId && !request.IsActive)
                throw new ArgumentException("You cannot deactivate your own account.");

            var user = await GetUserOrThrowAsync(userId);
            user.IsActive = request.IsActive;
            await users.UpdateAsync(user);

            return user.ToListItemDto();
        }

        private async Task<User> GetUserOrThrowAsync(int userId) =>
            await users.GetByIdAsync(userId)
                ?? throw new NotFoundException($"User {userId} was not found.");
        public async Task<UserListItemDto> GetUserByIdAsync(int userId)
        {
            var user = await GetUserOrThrowAsync(userId);
            return user.ToListItemDto();
        }

        public async Task<UserProfileDto> GetProfileAsync(int userId)
        {
            var user = await GetUserOrThrowAsync(userId);
            return user.ToProfileDto();
        }

        public async Task<UserProfileDto> UpdateProfileAsync(int userId, UpdateProfileRequestDto request)
        {
            await updateProfileValidator.ValidateAndThrowAsync(request);

            var user = await GetUserOrThrowAsync(userId);
            user.FullName = request.FullName.Trim();
            user.PhoneNumber = request.PhoneNumber.Trim();
            await users.UpdateAsync(user);

            return user.ToProfileDto();
        }
    }
}
