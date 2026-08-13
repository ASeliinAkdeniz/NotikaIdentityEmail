namespace NotikaIdentityEmail.Entities
{
    public class Message
    {
        public int MessageId { get; set; }
        public string SenderMail { get; set; } = string.Empty;
        public string ReceiverMail { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateTime SendDate { get; set; }
        public string  MessageDetail { get; set; } = string.Empty;
        public bool  IsRead { get; set; }
        public int  CategoryID { get; set; }
        public Category  Category { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsStarred { get; set; }
    }
}
