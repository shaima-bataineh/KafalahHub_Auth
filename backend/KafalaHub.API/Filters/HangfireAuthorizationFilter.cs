using Hangfire.Dashboard;
using Microsoft.AspNetCore.Authentication;

namespace KafalaHub.API.Filters;

public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        var result = httpContext.AuthenticateAsync("HangfireCookie").GetAwaiter().GetResult();

        return result.Succeeded &&result.Principal.IsInRole("Admin");
    }
}
