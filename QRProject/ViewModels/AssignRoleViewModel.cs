using System.ComponentModel.DataAnnotations;

namespace QRProject.ViewModels
{
    public class AssignRoleViewModel
    {
        [RegularExpression(@"^[^<>]*$", ErrorMessage = "Script etiketlerine izin verilmez.")]
        public string UserId { get; set; }
        public List<string> Roles { get; set; }
    }
}
