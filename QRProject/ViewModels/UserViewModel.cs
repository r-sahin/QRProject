namespace QRProject.ViewModels
{
    public class UserViewModel
    {
        public string Id { get; set; }
        public string NameSurname { get; set; }
        public string Email { get; set; }
        public DateTime CreatedTime { get; set; }
        public string CreatedPerson { get; set; }
        public List<string> Roles { get; set; }
    }
}
