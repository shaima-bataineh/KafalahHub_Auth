namespace KafalaHub.Core.Security;

public interface ICurrentUserService
{
    // null when there is no signed-in user (for example inside a background job)
    int? UserId { get; }
}