using System.ComponentModel.DataAnnotations;

namespace QRProject.ViewModels
{
    public class ResetPasswordViewModel
    {
        [Display(Name = "Yeni Şifre:")]
        [Required(ErrorMessage = "Şifre Alanı Boş Bırakılamaz.")]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        public string Password { get; set; }

        [Display(Name = "Yeni Şifre Tekrarı:")]
        [Required(ErrorMessage = "Şifre Tekrar Alanı Boş Bırakılamaz.")]
        [Compare(nameof(Password), ErrorMessage = "Şifreler eşleşmiyor.")]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        public string ConfirmPassword { get; set; }
    }
}
