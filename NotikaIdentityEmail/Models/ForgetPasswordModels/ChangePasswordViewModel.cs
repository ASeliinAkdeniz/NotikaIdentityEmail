using System.ComponentModel.DataAnnotations;

namespace NotikaIdentityEmail.Models.ForgetPasswordModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Mevcut şifrenizi giriniz.")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Yeni şifrenizi giriniz.")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Yeni şifrenizi tekrar giriniz.")]
        [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor.")]
        public string ConfirmPassword { get; set; }
    }
}