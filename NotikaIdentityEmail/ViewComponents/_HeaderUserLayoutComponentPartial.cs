using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;

namespace NotikaIdentityEmail.ViewComponents
{
    public class _HeaderUserLayoutComponentPartial : ViewComponent    
    {

        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;
        public _HeaderUserLayoutComponentPartial(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userValue = await _userManager.FindByNameAsync(User.Identity.Name);
            var userEmail = userValue?.Email;

            // Rozet, "gelmiş toplam mesaj" değil "okunmamış mesaj" sayısını göstermeli.
            ViewBag.userEmailCount = userEmail == null
                ? 0
                : _context.Messages.Count(x => x.ReceiverMail == userEmail && !x.IsRead);

            ViewBag.notificationCount = _context.Notifications.Count();
            return View();
        }
    }
}
