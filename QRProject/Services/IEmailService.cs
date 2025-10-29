namespace QRProject.Services
{
    public interface IEmailService
    {
        Task<bool> SendQrEmail(string QrCode, string ToEmail,string NameSurname);
        Task SendResetPasswordEmail(string resetEmailLink, string toEmail);
    }
}
