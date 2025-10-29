namespace QRProject.Areas.Admin.Models
{
    public class KatilimciViewModel
    {
        public Guid Id { get; set; }
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string ZiyaretSebebi { get; set; }
        public string QrCode { get; set; }
        public bool MailGöderildiMi { get; set; }
        public string Kurumu { get; set; }
        public DateTime GirisTarihi { get; set; }
        
    }
}
