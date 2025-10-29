using QRCoder;

namespace QRProject.Areas.Admin.QrCode
{
    public class QrCodeHelper
    {
        public static void GenerateQrCode(Guid id, string filePath)
        {

            using (var qrGenerator = new QRCodeGenerator())
            {
                var qrCodeData = qrGenerator.CreateQrCode(id.ToString(), QRCodeGenerator.ECCLevel.Q);
                var qrCodeImage = new PngByteQRCode(qrCodeData);
                var qrCodeBytes = qrCodeImage.GetGraphic(20);
                File.WriteAllBytes(filePath, qrCodeBytes);
            }
        }



    }
}
