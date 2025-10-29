using System.ComponentModel.DataAnnotations;

namespace QRProject.ViewModels
{
    public class UpdateRoleViewModel
    {
        public string Id { get; set; }
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        public string RoleName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string CreatedPerson { get; set; }
        public string UpdatedPerson { get; set; }
    }
}
