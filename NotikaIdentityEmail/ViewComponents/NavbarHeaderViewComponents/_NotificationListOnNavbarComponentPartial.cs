using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Models;

namespace NotikaIdentityEmail.ViewComponents.NavbarHeaderViewComponents
{
    public class _NotificationListOnNavbarComponentPartial : ViewComponent
    {
        private readonly EmailContext _context;

        public _NotificationListOnNavbarComponentPartial(EmailContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            bool isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");

            var model = new NotificationNavbarViewModel { IsAdmin = isAdmin };

            if (isAdmin)
            {
                // Admin: onay bekleyen yorumlar
                model.Comments = _context.Comments
                    .Include(c => c.AppUser)
                    .Where(c => c.CommentStatus == "Onay Bekliyor")
                    .OrderByDescending(c => c.CommentDate)
                    .ToList();
            }
            else
            {
                // Normal kullanıcı: son onaylı yorumlar (forumda görünenler)
                model.Comments = _context.Comments
                    .Include(c => c.AppUser)
                    .Where(c => c.CommentStatus == "Onaylandı")
                    .OrderByDescending(c => c.CommentDate)
                    .Take(5)
                    .ToList();
            }

            return View(model);
        }
    }
}