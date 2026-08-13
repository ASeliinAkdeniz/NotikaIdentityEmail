namespace NotikaIdentityEmail.Entities
{
    public class Category
    {
        public  int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryIconUrl { get; set; } = string.Empty;
        public bool CategoryStatus { get; set; }
    }
}
