namespace NotikaIdentityEmail.Entities
{
    public class Comment
    {
        public int CommentId { get; set; }
        public string CommentDetail { get; set; } = string.Empty;
        public DateTime CommentDate { get; set; }
        public string CommentStatus { get; set; } = string.Empty;
        public string AppUserId { get; set; } = string.Empty;
        public AppUser AppUser { get; set; }
    }
}