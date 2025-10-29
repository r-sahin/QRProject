using Microsoft.AspNetCore.Identity;

namespace QRProject.Models
{
    public class AppUser:IdentityUser
    {
        public string? NameSurname { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime CreatedTime { get; set; }
        public string? CreatedPerson { get; set; }
    }
}
