using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;
using NotikaIdentityEmail.Models.MessageViewModels;

namespace NotikaIdentityEmail.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Inbox()
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            if (user == null)
            {
                return RedirectToAction("UserLogin", "Login");
            }

            var values = (from m in _context.Messages
                          join u in _context.Users
                          on m.SenderMail equals u.Email into userGroup
                          from sender in userGroup.DefaultIfEmpty()

                          join c in _context.Categories
                          on m.CategoryID equals c.CategoryID into categoryGroup
                          from category in categoryGroup.DefaultIfEmpty()

                          where m.ReceiverMail == user.Email && m.IsDeleted == false
                          select new MessageWithSenderInfoViewModel
                          {
                              MessageId = m.MessageId,
                              MessageDetail = m.MessageDetail,
                              Subject = m.Subject,
                              SendDate = m.SendDate,
                              SenderEmail = m.SenderMail,
                              SenderName = sender != null ? sender.Name : "Bilinmeyen",
                              SenderSurname = sender != null ? sender.Surname : "Kullanıcı",
                              CategoryName = category != null ? category.CategoryName : "Kategori Yok",
                              IsRead = m.IsRead ? "Okundu" : "Okunmadı",
                              IsStarred = m.IsStarred,
                              SenderImageUrl = sender != null ? sender.ImageUrl : null,
                          }).ToList();

            return View(values);
        }

        public async Task<IActionResult> Sendbox()
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            if (user == null)
            {
                return RedirectToAction("UserLogin", "Login");
            }

            var values = (from m in _context.Messages
                          join u in _context.Users
                          on m.ReceiverMail equals u.Email into userGroup
                          from receiver in userGroup.DefaultIfEmpty()

                          join c in _context.Categories
                          on m.CategoryID equals c.CategoryID into categoryGroup
                          from category in categoryGroup.DefaultIfEmpty()

                          where m.SenderMail == user.Email && m.IsDeleted == false
                          select new MessageWithReceiverInfoViewModel
                          {
                              MessageId = m.MessageId,
                              MessageDetail = m.MessageDetail,
                              Subject = m.Subject,
                              SendDate = m.SendDate,
                              ReceiverEmail = m.ReceiverMail,
                              ReceiverName = receiver != null ? receiver.Name : "Bilinmeyen",
                              ReceiverSurname = receiver != null ? receiver.Surname : "Kullanıcı",
                              CategoryName = category != null ? category.CategoryName : "Kategori Yok",
                              IsStarred = m.IsStarred,
                              ReceiverImageUrl = receiver != null ? receiver.ImageUrl : null,
                          }).ToList();

            return View(values);
        }

        public async Task<IActionResult> MessageDetail(int id)
        {
            var value = _context.Messages.FirstOrDefault(x => x.MessageId == id);
            if (value == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.FindByNameAsync(User.Identity!.Name!);

            // Okundu işaretle (alıcı okuyunca)
            if (currentUser != null && value.ReceiverMail == currentUser.Email && !value.IsRead)
            {
                value.IsRead = true;
                _context.SaveChanges();
            }

            // Karşı tarafı belirle: bana geldiyse gönderen, ben gönderdiysem alıcı
            string contactEmail = (currentUser != null && value.ReceiverMail == currentUser.Email)
                ? value.SenderMail
                : value.ReceiverMail;

            // Karşı tarafın profilini çek
            var contact = _context.Users.FirstOrDefault(u => u.Email == contactEmail);

            // Bu kişiyle kaç mesajlaştık (iki yönlü)
            int count = 0;
            if (currentUser != null)
            {
                count = _context.Messages.Count(m =>
                    (m.SenderMail == contactEmail && m.ReceiverMail == currentUser.Email) ||
                    (m.SenderMail == currentUser.Email && m.ReceiverMail == contactEmail));
            }

            var model = new MessageDetailViewModel
            {
                MessageId = value.MessageId,
                Subject = value.Subject,
                MessageDetail = value.MessageDetail,
                SendDate = value.SendDate,
                SenderMail = value.SenderMail,
                ReceiverMail = value.ReceiverMail,
                ContactEmail = contactEmail,
                ContactName = contact?.Name ?? "Bilinmeyen",
                ContactSurname = contact?.Surname ?? "Kullanıcı",
                ContactImageUrl = contact?.ImageUrl,
                ContactCity = contact?.City,
                MessageCountWithContact = count,
                IsStarred = value.IsStarred
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult ComposeMessage(string receiver)
        {
            var categories = _context.Categories.ToList();
            ViewBag.v = categories.Select(c => new SelectListItem
            {
                Text = c.CategoryName,
                Value = c.CategoryID.ToString()
            }).ToList();

            // Dashboard'dan "Mesaj At" ile gelindiyse alıcı önceden dolu gelsin
            var model = new NotikaIdentityEmail.Models.MessageViewModels.ComposeMessageViewModel
            {
                ReceiverMail = receiver
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ComposeMessage(ComposeMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.v = _context.Categories.Select(c => new SelectListItem
                {
                    Text = c.CategoryName,
                    Value = c.CategoryID.ToString()
                }).ToList();
                return View(model);
            }

            var currentUser = await _userManager.FindByNameAsync(User.Identity!.Name!);

            // ViewModel'den gerçek entity'yi burada, sunucuda kuruyoruz
            var message = new Message
            {
                ReceiverMail = model.ReceiverMail,
                Subject = model.Subject,
                MessageDetail = model.MessageDetail,
                CategoryID = model.CategoryID,
                SenderMail = currentUser?.Email,
                SendDate = DateTime.Now,
                IsRead = false
            };

            _context.Messages.Add(message);
            _context.SaveChanges();

            return RedirectToAction("Sendbox");
        }
        public async Task<IActionResult> GetMessageListByCategory(int id)
        {
            var currentUser = await _userManager.FindByNameAsync(User.Identity!.Name!);
            var receiverEmail = currentUser?.Email;

            var values = (from m in _context.Messages
                          join u in _context.Users
                          on m.SenderMail equals u.Email into userGroup
                          from sender in userGroup.DefaultIfEmpty()

                          join c in _context.Categories
                          on m.CategoryID equals c.CategoryID into categoryGroup
                          from category in categoryGroup.DefaultIfEmpty()

                          where m.ReceiverMail == receiverEmail && m.CategoryID == id && m.IsDeleted == false
                          select new MessageWithSenderInfoViewModel
                          {
                              MessageId = m.MessageId,
                              Subject = m.Subject,
                              MessageDetail = m.MessageDetail,
                              SendDate = m.SendDate,
                              SenderEmail = m.SenderMail,
                              SenderName = sender != null ? sender.Name : "Bilinmeyen",
                              SenderSurname = sender != null ? sender.Surname : "Kullanıcı",
                              CategoryName = category != null ? category.CategoryName : "Kategori Yok",
                              SenderImageUrl = sender != null ? sender.ImageUrl : null,
                              IsRead = m.IsRead ? "Okundu" : "Okunmadı",
                          }).OrderByDescending(x => x.SendDate).ToList();

            return View(values);
        }
        public IActionResult DeleteMessage(int id)
        {
            var value = _context.Messages.Find(id);
            if (value != null)
            {
                value.IsDeleted = true;
                _context.SaveChanges();
            }
            return RedirectToAction("Inbox");
        }
        // Çöp kutusu — silinmiş mesajları göster
        public async Task<IActionResult> DeletedMessages()
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            if (user == null)
            {
                return RedirectToAction("UserLogin", "Login");
            }

            var values = (from m in _context.Messages
                          join u in _context.Users
                          on m.SenderMail equals u.Email into userGroup
                          from sender in userGroup.DefaultIfEmpty()
                          join c in _context.Categories
                          on m.CategoryID equals c.CategoryID into categoryGroup
                          from category in categoryGroup.DefaultIfEmpty()
                          where (m.ReceiverMail == user.Email || m.SenderMail == user.Email) && m.IsDeleted == true
                          select new MessageWithSenderInfoViewModel
                          {
                              MessageId = m.MessageId,
                              MessageDetail = m.MessageDetail,
                              Subject = m.Subject,
                              SendDate = m.SendDate,
                              SenderEmail = m.SenderMail,
                              SenderName = sender != null ? sender.Name : "Bilinmeyen",
                              SenderSurname = sender != null ? sender.Surname : "Kullanıcı",
                              CategoryName = category != null ? category.CategoryName : "Kategori Yok",
                              IsRead = m.IsRead ? "Okundu" : "Okunmadı",
                              SenderImageUrl = sender != null ? sender.ImageUrl : null,
                          }).ToList();

            return View(values);
        }

        // Geri al
        public IActionResult RestoreMessage(int id)
        {
            var value = _context.Messages.Find(id);
            if (value != null)
            {
                value.IsDeleted = false;
                _context.SaveChanges();
            }
            return RedirectToAction("DeletedMessages");
        }

        // Kalıcı sil
        public IActionResult PermanentDelete(int id)
        {
            var value = _context.Messages.Find(id);
            if (value != null)
            {
                _context.Messages.Remove(value);
                _context.SaveChanges();
            }
            return RedirectToAction("DeletedMessages");
        }
        // Yıldız durumunu değiştir (yıldızla / kaldır)
        public IActionResult ToggleStar(int id, string returnUrl)
        {
            var value = _context.Messages.Find(id);
            if (value != null)
            {
                value.IsStarred = !value.IsStarred;  // tersine çevir
                _context.SaveChanges();
            }
            // Nereden gelindiyse oraya dön
            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Inbox");
        }

        // Yıldızlı mesajlar (gelen + giden, silinmemiş)
        public async Task<IActionResult> StarredMessages()
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            if (user == null)
            {
                return RedirectToAction("UserLogin", "Login");
            }

            var values = (from m in _context.Messages
                          join u in _context.Users
                          on m.SenderMail equals u.Email into userGroup
                          from sender in userGroup.DefaultIfEmpty()
                          join c in _context.Categories
                          on m.CategoryID equals c.CategoryID into categoryGroup
                          from category in categoryGroup.DefaultIfEmpty()
                          where (m.ReceiverMail == user.Email || m.SenderMail == user.Email)
                                && m.IsStarred == true && m.IsDeleted == false
                          select new MessageWithSenderInfoViewModel
                          {
                              MessageId = m.MessageId,
                              MessageDetail = m.MessageDetail,
                              Subject = m.Subject,
                              SendDate = m.SendDate,
                              SenderEmail = m.SenderMail,
                              SenderName = sender != null ? sender.Name : "Bilinmeyen",
                              SenderSurname = sender != null ? sender.Surname : "Kullanıcı",
                              CategoryName = category != null ? category.CategoryName : "Kategori Yok",
                              IsRead = m.IsRead ? "Okundu" : "Okunmadı",
                              IsStarred = m.IsStarred,
                              SenderImageUrl = sender != null ? sender.ImageUrl : null,
                          }).OrderByDescending(x => x.SendDate).ToList();

            return View(values);
        }
    }
}
