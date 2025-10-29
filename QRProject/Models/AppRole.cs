using Microsoft.AspNetCore.Identity;

namespace QRProject.Models
{
    public class AppRole:IdentityRole
    {
        public DateTime CreatedTime { get; set; } = DateTime.Now;

        public DateTime? UpdatedTime { get; set; }
        public string? CreatedPerson { get; set; } = "Sistem";
        public string? UpdatedPerson { get; set; }
    }
}
