using System.ComponentModel.DataAnnotations;

namespace QRProject.ViewModels
{
    public class SigninViewModel
    {
        [Required(ErrorMessage ="Email Alanını doldurmak zorunludur")]
        [EmailAddress(ErrorMessage ="Geçersiz email girdiniz")]
        [Display(Name ="Email")]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        public string Email { get; set; }

        [Required(ErrorMessage ="Şifre alanı boş bırakılamaz.")]
        [Display(Name ="Şifre")]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        public string Password { get; set; }
    }
}
