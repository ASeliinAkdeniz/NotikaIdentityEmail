namespace NotikaIdentityEmail.Models.MessageViewModels
{
    public class MessageDetailViewModel
    {
        // Mesaj bilgileri
        public int MessageId { get; set; }
        public string Subject { get; set; }
        public string MessageDetail { get; set; }
        public DateTime SendDate { get; set; }
        public string SenderMail { get; set; }
        public string ReceiverMail { get; set; }
        public bool IsStarred { get; set; }

        // Karşı tarafın profili (yan panel)
        public string ContactName { get; set; }
        public string ContactSurname { get; set; }
        public string ContactEmail { get; set; }
        public string ContactImageUrl { get; set; }
        public string ContactCity { get; set; }
        public int MessageCountWithContact { get; set; }
    }
}