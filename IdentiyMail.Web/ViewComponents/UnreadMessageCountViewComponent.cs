using IdentiyMail.Web.Context;
using IdentiyMail.Web.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentiyMail.Web.ViewComponents
{
    public class UnreadMessageCountViewComponent(
        AppDbContext _context,
        UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userIdValue = _userManager.GetUserId(HttpContext.User);

            if (!int.TryParse(userIdValue, out var userId))
            {
                return Content(string.Empty);
            }

            var unreadCount = await _context.UserMessages
                .AsNoTracking()
                .CountAsync(x =>
                    x.ReceiverId == userId &&
                    !x.IsRead &&
                    !x.IsDeletedByReceiver);

            return View(unreadCount);
        }
    }
}
