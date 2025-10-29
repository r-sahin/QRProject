using System.ComponentModel.DataAnnotations;

namespace QRProject.ViewModels
{
    public class SignupViewModel
    {
        [Required(ErrorMessage = "Ad Soyad Alanı boş bırakılamaz!")]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        public string NameSurname { get; set; }
        [Required(ErrorMessage ="Kullanıcı adı alanı boş bırakılamaz.")]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        public string UserName { get; set; }
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        [Required(ErrorMessage ="Email alanı boş bırakılamaz.")]
        public string Email { get; set; }
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        [DataType(DataType.Password)]
        [MinLength(10,ErrorMessage ="Şifreniz en az 10 karakterden oluşmalıdır")]
        [Required(ErrorMessage ="Şifre alanı boş bırakılamaz.")]
        public string Password { get; set; }

        [Compare(nameof(Password),ErrorMessage ="Şifreler aynı değil")]
        [Required(ErrorMessage ="Şifre tekrar alanı boş bırakılamaz")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        public string ConfirmPassword { get; set; }
        
       
    }
}
