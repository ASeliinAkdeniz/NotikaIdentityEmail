using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models.DashboardModels;

namespace NotikaIdentityEmail.Controllers
{
    [Authorize] // Giriş yapan herkes girer; içeride role göre içerik değişir
    public class DashboardController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DashboardController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            if (user == null)
            {
                return RedirectToAction("UserLogin", "Login");
            }

            var model = new DashboardViewModel();

            // ── 1) Profil kartı ──
            model.Name = user.Name;
            model.Surname = user.Surname;
            model.Email = user.Email;
            model.City = user.City;
            model.ImageUrl = user.ImageUrl;
            model.UserName = user.UserName;
            model.PhoneNumber = user.PhoneNumber;

            // ── 2) Kullanıcının kendi mesaj istatistikleri ──
            model.UnreadMessageCount = _context.Messages
                .Count(m => m.ReceiverMail == user.Email && m.IsRead == false);

            model.InboxMessageCount = _context.Messages
                .Count(m => m.ReceiverMail == user.Email);

            model.SentMessageCount = _context.Messages
                .Count(m => m.SenderMail == user.Email);

            // ── 3) Mesajlaştığı kişiler ──
            // Ona mesaj GÖNDERENLER + onun mesaj GÖNDERDİKLERİ, birleştir, tekrarları at
            var incomingEmails = _context.Messages
                .Where(m => m.ReceiverMail == user.Email)
                .Select(m => m.SenderMail);

            var outgoingEmails = _context.Messages
                .Where(m => m.SenderMail == user.Email)
                .Select(m => m.ReceiverMail);

            var contactEmails = incomingEmails
                .Union(outgoingEmails)          // birleştir + tekrarları at
                .Where(email => email != user.Email) // kendini listeleme
                .ToList();

            // Her email için sistemde kayıtlı kullanıcı var mı? Varsa ad-soyad ekle
            foreach (var email in contactEmails)
            {
                var contactUser = await _userManager.FindByEmailAsync(email);
                model.Contacts.Add(new ContactViewModel
                {
                    Email = email,
                    Name = contactUser?.Name,
                    Surname = contactUser?.Surname
                });
            }

            // ── 4) Admin bölümü (sadece admin/superadmin için) ──
            if (User.IsInRole("Admin") || User.IsInRole("SuperAdmin"))
            {
                model.IsAdminView = true;

                var allUsers = await _userManager.Users.ToListAsync();
                model.TotalUsers = allUsers.Count;
                model.ActiveUsers = allUsers.Count(u => u.IsActive);
                model.PassiveUsers = allUsers.Count(u => !u.IsActive);

                model.TotalMessages = _context.Messages.Count();
                model.TotalCategories = _context.Categories.Count();

                model.PendingCommentCount = _context.Comments.Count(c => c.CommentStatus == "Onay Bekliyor");
            }

            return View(model);
        }
    }
}