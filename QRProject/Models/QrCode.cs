namespace QRProject.Models
{
    public class QrCode
    {
        public Guid QrCodeId { get; set; } = Guid.NewGuid();

        public string QRCodeFilePath { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
