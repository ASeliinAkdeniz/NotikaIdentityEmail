using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models;

namespace NotikaIdentityEmail.ViewComponents
{
    public class _NavbarUserLayoutComponentPartial : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;

        public _NavbarUserLayoutComponentPartial(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);

            var model = new NavbarViewModel
            {
                User = user
            };
            if (User.IsInRole("Admin") || User.IsInRole("SuperAdmin"))
            {
                model.NotificationCount = _context.Comments.Count(c => c.CommentStatus == "Onay Bekliyor");
            }
            else
            {
                model.NotificationCount = _context.Comments.Count(c => c.CommentStatus == "Onaylandı");
            }
            return View(model);
        }
    }
}