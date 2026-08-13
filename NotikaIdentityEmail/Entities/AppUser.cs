using Microsoft.AspNetCore.Identity;

namespace NotikaIdentityEmail.Entities
{
    public class AppUser:IdentityUser
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int? ActivationCode { get; set; }
        public List<Comment> Comments { get; set; }
        public bool IsActive { get; set; }
    }
}
