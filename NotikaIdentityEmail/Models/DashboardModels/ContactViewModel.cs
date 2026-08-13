namespace NotikaIdentityEmail.Models.DashboardModels
{
    // Dashboard'da "mesajlaştığın kişiler" listesindeki tek bir kişiyi temsil eder.
    public class ContactViewModel
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }

        // View'da rahat kullanmak için birleşik isim.
        // Kayıtlı değilse ad-soyad boş olur, o yüzden email'e düşeriz.
        public string DisplayName =>
            string.IsNullOrWhiteSpace(Name) && string.IsNullOrWhiteSpace(Surname)
                ? Email
                : $"{Name} {Surname}";
    }
}