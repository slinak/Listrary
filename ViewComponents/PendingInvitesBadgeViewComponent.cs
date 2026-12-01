using System.Security.Claims;
using ListManager.Controllers;
using ListManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ListManager.ViewComponents;

// Count of circle invitations waiting on the signed-in user, shown as a badge on the Circles nav link.
public class PendingInvitesBadgeViewComponent : ViewComponent
{
    private const string CacheKey = "PendingInvitesCount";
    private readonly ApplicationDbContext _context;

    public PendingInvitesBadgeViewComponent(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        // The layout renders the badge in both the sidebar and the mobile tab bar; query once per request.
        if (HttpContext.Items[CacheKey] is not int count)
        {
            var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var email = UserClaimsPrincipal.FindFirstValue(ClaimTypes.Email);
            count = await CirclesHelper.PendingInvitationsFor(_context.CircleInvitations, userId, email).CountAsync();
            HttpContext.Items[CacheKey] = count;
        }

        return View(count);
    }
}
