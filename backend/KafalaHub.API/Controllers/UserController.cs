using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.DTOs.Users;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService userService) : ControllerBase
    {
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PagedResultDto<UserListItemDto>>> GetUsers([FromQuery] UserQueryDto query) =>
            Ok(await userService.SearchUsersAsync(query));

        [HttpPut("{id:int}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserListItemDto>> AssignRole(int id, AssignRoleRequestDto request) =>
            Ok(await userService.AssignRoleAsync(CurrentUserId, id, request));

        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserListItemDto>> SetStatus(int id, SetUserStatusRequestDto request) =>
            Ok(await userService.SetActiveAsync(CurrentUserId, id, request));

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserListItemDto>> GetUserById(int id) =>
            Ok(await userService.GetUserByIdAsync(id));
        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<UserProfileDto>> GetMe() =>
            Ok(await userService.GetProfileAsync(CurrentUserId));

        [HttpPut("me")]
        [Authorize]
        public async Task<ActionResult<UserProfileDto>> UpdateMe(UpdateProfileRequestDto request) =>
            Ok(await userService.UpdateProfileAsync(CurrentUserId, request));

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserListItemDto>> CreateUser(CreateUserRequestDto request)
        {
            var created = await userService.CreateUserAsync(request);
            return CreatedAtAction(nameof(GetUserById), new { id = created.Id }, created);
        }
        [HttpPut("me/password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequestDto request)
        {
            await userService.ChangePasswordAsync(CurrentUserId, request);
            return NoContent();
        }
    }
}
