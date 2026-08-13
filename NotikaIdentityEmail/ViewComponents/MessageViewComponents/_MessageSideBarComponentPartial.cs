using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;

namespace NotikaIdentityEmail.ViewComponents.MessageViewComponents
{
    public class _MessageSidebarComponentPartial: ViewComponent
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public _MessageSidebarComponentPartial(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            if (user != null)
            {
                ViewBag.sendMessageCount = _context.Messages.Where(x => x.SenderMail == user.Email && x.IsDeleted == false).Count();
                ViewBag.receiveMessageCount = _context.Messages.Where(x => x.ReceiverMail == user.Email && x.IsDeleted == false).Count();
                ViewBag.deletedMessageCount = _context.Messages.Where(x => (x.SenderMail == user.Email || x.ReceiverMail == user.Email) && x.IsDeleted == true).Count();
            }
            return View();
        }
    }
}
