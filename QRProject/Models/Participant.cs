using System.ComponentModel.DataAnnotations;

namespace QRProject.Models
{
    public class Participant
    {
        [Key]
        public Guid? ParticipantId { get; set; }
        public string NameSurname { get; set; }
        public string TCKimlikNo { get; set; }
        public string Email { get; set; }
        public DateTime GelecegiTarih { get; set; }
        public string ZiyaretSebebi { get; set; }
        public bool MailAtildiMi { get; set; }
        public string QRCode { get; set; }
        public string Kurumu { get; set; }
        public ICollection<ParticipantEntry> ParticipantEntries { get; set; }
    }
}
