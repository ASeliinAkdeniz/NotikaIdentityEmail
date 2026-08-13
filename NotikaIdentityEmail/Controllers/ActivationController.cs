using Microsoft.AspNetCore.Mvc;
using NotikaIdentityEmail.Context;

namespace NotikaIdentityEmail.Controllers
{
    public class ActivationController : Controller
    {
        private readonly EmailContext _context;

        public ActivationController(EmailContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult UserActivation()
        {
            var userId = TempData["ActivationUserId"];
            TempData["ActivationUserId"] = userId;
            return View();
        }

        [HttpPost]
        public IActionResult UserActivation(int userCodeParameter)
        {
            var userId = TempData["ActivationUserId"]?.ToString();
            if (string.IsNullOrEmpty(userId))
            {
                ModelState.AddModelError("", "Doğrulama oturumu sona erdi, lütfen tekrar kayıt olun.");
                return View();
            }

            var value = _context.Users.FirstOrDefault(x => x.Id == userId);
            if (value == null)
            {
                ModelState.AddModelError("", "Kullanıcı bulunamadı, lütfen tekrar kayıt olun.");
                return View();
            }

            if (userCodeParameter == value.ActivationCode)
            {
                value.EmailConfirmed = true;
                _context.SaveChanges();
                return RedirectToAction("UserLogin", "Login");
            }

            TempData["ActivationUserId"] = userId;
            ModelState.AddModelError("", "Doğrulama kodu hatalı.");
            return View();
        }
    }
}
