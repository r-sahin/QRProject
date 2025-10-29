namespace QRProject.Areas.Admin.Models
{
    public class ParticipantStatisticViewModel
    {
        public string Kurumu { get; set; }
        public int KurumuToplamı { get; set; }
        public string ZiyaretSebebi { get; set; }
        public int ZiyaretSebebiToplam { get; set; }
    }

    public class ParticipantStatisticResultViewModel
    {
        public List<ParticipantStatisticViewModel> KurumuToplamı { get; set; }
        public List<ParticipantStatisticViewModel> ZiyaretSebebiToplam { get; set; }
        public int TotalParticipant { get; set; }
    }
}
