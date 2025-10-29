using System.ComponentModel.DataAnnotations;

namespace QRProject.Models
{
    public class ParticipantEntry
    {
        [Key]
        public Guid ParticipantEntryId { get; set; }
        public Guid ParticipantId { get; set; }
        public Participant Participant { get; set; }
        public bool GeldiMiGelmediMi { get; set; }
        public DateTime GeldigiTarih { get; set; }
  
    }
}
