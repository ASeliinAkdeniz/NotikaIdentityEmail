namespace NotikaIdentityEmail.Models.DashboardModels
{
    public class DashboardViewModel
    {
        // ── Profil kartı (herkes görür) ──
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string City { get; set; }
        public string ImageUrl { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }

        // ── Kullanıcının mesaj istatistikleri (herkes görür) ──
        public int UnreadMessageCount { get; set; }   // okunmamış gelen
        public int SentMessageCount { get; set; }      // toplam giden
        public int InboxMessageCount { get; set; }     // toplam gelen

        // ── Mesajlaştığı kişiler (herkes görür) ──
        // "Tekrar mesaj at" butonu için email listesi
        public List<ContactViewModel> Contacts { get; set; } = new List<ContactViewModel>();

        // ── Sadece admin/superadmin görür ──
        public bool IsAdminView { get; set; }          // admin bölümü açılsın mı?
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int PassiveUsers { get; set; }
        public int TotalMessages { get; set; }
        public int TotalCategories { get; set; }
        // Forum'u yapınca dolduracağız; şimdilik 0 kalır:
        public int PendingCommentCount { get; set; }
    }
}