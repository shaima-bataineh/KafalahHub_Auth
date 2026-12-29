using System.Security.Claims;
using KafalaHub.Core.Security;

namespace KafalaHub.API.Security;

public class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    public int? UserId =>
      int.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
        ? id
        : null;
}