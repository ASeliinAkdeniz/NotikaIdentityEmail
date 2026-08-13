using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotikaIdentityEmail.Context;

namespace NotikaIdentityEmail.Controllers
{
    [Route("api/categories")]                              // Adres: /api/categories
    [ApiController]                                        // Bu bir API, HTML değil JSON döner
    [IgnoreAntiforgeryToken]                                // Program.cs'teki global CSRF filtresi API'yi engellemesin (Postman/JWT ile test edilecek)
    [Authorize(AuthenticationSchemes = "Bearer")]          // KAPININ BEKÇİSİ: sadece geçerli JWT girer
    public class CategoriesApiController : ControllerBase   // Dikkat: Controller değil, ControllerBase
    {
        private readonly EmailContext _context;

        public CategoriesApiController(EmailContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetCategories()
        {
            var categories = _context.Categories
                .Select(c => new
                {
                    c.CategoryID,
                    c.CategoryName,
                    c.CategoryStatus
                })
                .ToList();

            return Ok(categories);   // Ok() = HTTP 200 + JSON verisi
        }
      
    }
}