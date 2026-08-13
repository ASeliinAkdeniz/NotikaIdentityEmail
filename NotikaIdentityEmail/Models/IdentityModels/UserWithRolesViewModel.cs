using NotikaIdentityEmail.Entities;

namespace NotikaIdentityEmail.Models.IdentityModels
{
    public class UserWithRolesViewModel
    {
        public AppUser User { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }
}