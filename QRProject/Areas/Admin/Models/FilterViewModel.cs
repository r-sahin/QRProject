namespace QRProject.Areas.Admin.Models
{
    public class FilterViewModel
    {
        public int? Ay { get; set; }
        public int? Gun { get; set; }
        public int? yil { get; set; }
        public List<KatilimciViewModel> Participants { get; set; }
    }
}
