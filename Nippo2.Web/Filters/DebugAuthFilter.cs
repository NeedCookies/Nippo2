using Microsoft.AspNetCore.Mvc.Filters;

namespace Nippo2.Web.Filters;

public class DebugAuthFilter : IAuthorizationFilter
{
    private readonly ILogger<DebugAuthFilter> _logger;

    public DebugAuthFilter(ILogger<DebugAuthFilter> logger)
    {
        _logger = logger;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        var isAuthenticated = user.Identity?.IsAuthenticated ?? false;

        _logger.LogInformation("=== Auth Debug ===");
        _logger.LogInformation("IsAuthenticated: {IsAuthenticated}", isAuthenticated);

        foreach (var claim in user.Claims)
        {
            _logger.LogInformation("Claim: {Type} = {Value}", claim.Type, claim.Value);
        }

        var roleClaim = user.FindFirst("role")?.Value;
        _logger.LogInformation("Role claim: {Role}", roleClaim);

        if (!isAuthenticated)
        {
            _logger.LogWarning("User is not authenticated!");
        }
    }
}
