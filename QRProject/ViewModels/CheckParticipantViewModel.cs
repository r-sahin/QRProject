using System.ComponentModel.DataAnnotations;

namespace QRProject.ViewModels
{
    public class CheckParticipantViewModel
    {
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        [Required(ErrorMessage ="TC Kimlik alanının doldurulması zorunludur!")]
        [MaxLength(11, ErrorMessage ="En fazla 11 karakter girebilirsiniz!s")]
        public string TCKimlikNo { get; set; }
    }
}
