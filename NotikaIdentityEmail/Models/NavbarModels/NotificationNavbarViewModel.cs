using NotikaIdentityEmail.Entities;

namespace NotikaIdentityEmail.Models
{
    public class NotificationNavbarViewModel
    {
        public List<Comment> Comments { get; set; } = new List<Comment>();
        public bool IsAdmin { get; set; }   // admin mi? (onay butonu göstermek için)
    }
}