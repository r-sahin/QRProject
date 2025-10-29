using System.ComponentModel.DataAnnotations;

namespace QRProject.ViewModels
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage ="Email Alanı boş bırakılamaz!")]
        [EmailAddress(ErrorMessage ="Geçersiz email formatı girildi")]
        [Display(Name ="Email")]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        public string Email { get; set; }
    }
}
