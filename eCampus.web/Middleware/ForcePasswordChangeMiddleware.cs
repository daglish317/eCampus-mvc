using System.Security.Claims;
using eCampus.web.Common;
using eCampus.web.Data;
using Microsoft.EntityFrameworkCore;

namespace eCampus.web.Middleware;

public class ForcePasswordChangeMiddleware
{
    private readonly RequestDelegate _next;

    public ForcePasswordChangeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ApplicationDbContext db)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var path = context.Request.Path;
            bool isExempt =
                path.StartsWithSegments(AppConstants.ForceChangePasswordPath) ||
                path.StartsWithSegments("/Account/Logout") ||
                path.StartsWithSegments("/Identity/Account/Logout") ||
                path.StartsWithSegments("/css") ||
                path.StartsWithSegments("/js") ||
                path.StartsWithSegments("/lib") ||
                path.StartsWithSegments("/favicon") ||
                path.StartsWithSegments("/_framework");

            if (!isExempt)
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId))
                {
                    var mustChange = await db.Users
                        .AsNoTracking()
                        .Where(u => u.Id == userId)
                        .Select(u => u.MustChangePassword)
                        .FirstOrDefaultAsync();

                    if (mustChange)
                    {
                        context.Response.Redirect(AppConstants.ForceChangePasswordPath);
                        return;
                    }
                }
            }
        }

        await _next(context);
    }
}
