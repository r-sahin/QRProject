using System.ComponentModel.DataAnnotations;

namespace QRProject.Areas.Admin.Models
{
    public class ParticipantImportViewModel
    {
        [Required(ErrorMessage ="Lütfen bir Excel dosyası seçiniz")]
        public IFormFile ExcelFile { get; set; }
        [Required(ErrorMessage = "Lütfen bir tarih seçiniz")]
        [DataType(DataType.DateTime)]
        public DateTime ComingDate { get; set; }
    }
}
