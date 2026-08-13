using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;

namespace NotikaIdentityEmail.Controllers
{
    public class CommentController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;

        public CommentController(EmailContext context, UserManager<AppUser> userManager, IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
        }

        public IActionResult UserComment()
        {
            var values = _context.Comments
                .Include(x => x.AppUser)
                .Where(x => x.CommentStatus == "Onaylandı")   // sadece onaylılar
                .OrderByDescending(x => x.CommentDate)          // en yeni üstte
                .ToList();
            return View("UserComments", values);
        }
        [Authorize(Roles = "SuperAdmin,Admin")]
        public IActionResult UserCommentList()
        {
            var values = _context.Comments
                .Include(x => x.AppUser)
                .OrderByDescending(x => x.CommentDate)
                .ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateComment()
        {
            return PartialView();
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateComment(Comment comment)
        {
            var user = await _userManager.FindByNameAsync(User.Identity!.Name!);
            if (user == null)
            {
                return RedirectToAction("UserLogin", "Login");
            }
            comment.AppUserId = user.Id;
            comment.CommentDate = DateTime.Now;


            //Toxic Bert Api
            using (var client = new HttpClient())
            {
                var apiKey = _configuration["HuggingFace:ApiKey"];
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                try
                {
                    var translateRequestBody = new
                    {
                        inputs = comment.CommentDetail
                    };
                    var translateJson = JsonSerializer.Serialize(translateRequestBody);
                    var translateContent = new StringContent(translateJson, Encoding.UTF8, "application/json");

                    var translateResponse = await client.PostAsync("https://api-inference.huggingface.co/models/Helsinki-NLP/opus-mt-tr-en", translateContent);
                    var translateResponseString = await translateResponse.Content.ReadAsStringAsync();

                    string englishText = comment.CommentDetail;
                    if (translateResponseString.TrimStart().StartsWith("["))
                    {
                        var translateDoc = JsonDocument.Parse(translateResponseString);
                        englishText = translateDoc.RootElement[0].GetProperty("translation_text").GetString();
                    }
                    var toxicRequestBody = new
                    {
                        inputs = englishText
                    };

                    var toxicJson = JsonSerializer.Serialize(toxicRequestBody);
                    var toxicContent = new StringContent(toxicJson, Encoding.UTF8, "application/json");
                    var toxicResponse = await client.PostAsync("https://api-inference.huggingface.co/models/unitary/toxic-bert", toxicContent);
                    var toxicResponseString = await toxicResponse.Content.ReadAsStringAsync();

                    if (toxicResponseString.TrimStart().StartsWith("["))
                    {
                        var toxicDoc = JsonDocument.Parse(toxicResponseString);
                        foreach (var item in toxicDoc.RootElement[0].EnumerateArray())
                        {
                            string label = item.GetProperty("label").GetString();
                            double score = item.GetProperty("score").GetDouble();
                            if (score > 0.5)
                            {
                                comment.CommentStatus = "Toksik Yorum";
                                break;
                            }
                        }
                    }
                    if (string.IsNullOrEmpty(comment.CommentStatus))
                    {
                        comment.CommentStatus = "Onay Bekliyor";
                    }
                }
                catch (Exception ex)
                {
                    comment.CommentStatus = "Onay Bekliyor";
                }
                _context.Comments.Add(comment);
                _context.SaveChanges();
                return RedirectToAction("UserComment");
            }
        }
        [Authorize(Roles = "SuperAdmin,Admin")]
        public IActionResult DeleteComment(int id)
        {
            var value = _context.Comments.Find(id);
            if (value != null)
            {
                _context.Comments.Remove(value);
                _context.SaveChanges();
            }
            return RedirectToAction("UserCommentList");
        }
        [Authorize(Roles = "SuperAdmin,Admin")]
        public IActionResult CommentStatusChangeToToxic(int id)
        {
            var value = _context.Comments.Find(id);
            if (value != null)
            {
                value.CommentStatus = "Toksik Yorum";
                _context.SaveChanges();
            }
            return RedirectToAction("UserCommentList");
        }
        [Authorize(Roles = "SuperAdmin,Admin")]
        public IActionResult CommentStatusChangeToPassive(int id)
        {
            var value = _context.Comments.Find(id);
            if (value != null)
            {
                value.CommentStatus = "Kaldırıldı";
                _context.SaveChanges();
            }
            return RedirectToAction("UserCommentList");
        }
        [Authorize(Roles = "SuperAdmin,Admin")]
        public IActionResult CommentStatusChangeToAcctive(int id, string returnUrl = null)
        {
            var value = _context.Comments.Find(id);
            if (value != null)
            {
                value.CommentStatus = "Onaylandı";
                _context.SaveChanges();
            }
            // Nereden gelindiyse oraya dön; yoksa liste sayfasına
            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("UserCommentList");
        }
    }
}