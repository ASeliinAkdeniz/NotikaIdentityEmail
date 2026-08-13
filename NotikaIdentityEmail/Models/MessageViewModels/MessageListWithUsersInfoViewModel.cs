namespace NotikaIdentityEmail.Models.MessageViewModels
{
    public class MessageListWithUsersInfoViewModel
    {
        public string FullName { get; set; }
        public string ProfileImageUrl { get; set; }
        public string MessageDetail { get; set; }
        public DateTime SendDate { get; set; }
        public int MessageId { get; set; }
        public bool IsRead { get; set; }
    }
}