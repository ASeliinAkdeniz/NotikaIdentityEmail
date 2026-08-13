using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models.MessageViewModels;

namespace NotikaIdentityEmail.ViewComponents.NavbarHeaderViewComponents
{
    public class _MessageListOnNavbarHeaderComponentPartial : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;
        public _MessageListOnNavbarHeaderComponentPartial(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userValue = await _userManager.FindByNameAsync(User.Identity.Name);
            var userEmail = userValue?.Email;
            if (userEmail == null)
            {
                return View(new List<MessageListWithUsersInfoViewModel>());
            }

            var values = (from message in _context.Messages
                          join user in _context.Users
                          on message.SenderMail equals user.Email
                          where message.ReceiverMail == userEmail
                          select new MessageListWithUsersInfoViewModel
                          {
                              MessageId = message.MessageId,
                              FullName = user.Name + " " + user.Surname,
                              ProfileImageUrl = user.ImageUrl,
                              SendDate = message.SendDate,
                              MessageDetail = message.MessageDetail,
                              IsRead = message.IsRead
                          })
                          .OrderBy(x => x.IsRead)             // okunmamışlar (false) önce
                          .ThenByDescending(x => x.SendDate)  // sonra en yeni
                          .Take(5)
                          .ToList();

            return View(values);
        }
    }
}