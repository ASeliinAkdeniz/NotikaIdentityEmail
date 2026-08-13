using NotikaIdentityEmail.Entities;

namespace NotikaIdentityEmail.Models
{
    public class NavbarViewModel
    {
        public AppUser User { get; set; }
        public int UnreadMessageCount { get; set; }
        public int NotificationCount { get; set; }
    }
}