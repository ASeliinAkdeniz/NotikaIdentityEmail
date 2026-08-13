using System.ComponentModel.DataAnnotations;

namespace NotikaIdentityEmail.Models.MessageViewModels
{
    public class ComposeMessageViewModel
    {
        [Required(ErrorMessage = "Alıcı email adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
        public string ReceiverMail { get; set; }

        [Required(ErrorMessage = "Konu zorunludur.")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Mesaj içeriği zorunludur.")]
        public string MessageDetail { get; set; }

        [Required(ErrorMessage = "Kategori seçiniz.")]
        public int CategoryID { get; set; }
    }
}