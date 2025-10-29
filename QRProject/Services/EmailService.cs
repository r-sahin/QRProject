
using Microsoft.Extensions.Options;
using QRProject.Models;
using QRProject.OptionModels;
using System.Net.Mail;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using System.Net.Mime;
using Microsoft.EntityFrameworkCore;

namespace QRProject.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly AppDbContext _appDbContext;


        public EmailService(IOptions<EmailSettings> options, AppDbContext appDbContext)
        {
            _settings = options.Value;
            _appDbContext = appDbContext;
        }

        private List<(string Email, string QrCode, string NameSurname)> GetEmailsAndQrCodesForTomorrowParticipants()
        {
            var tomorrow = DateTime.UtcNow.Date.AddDays(1);
            while (tomorrow.DayOfWeek == DayOfWeek.Sunday)
            {
                tomorrow = tomorrow.AddDays(1);
            }
            var data = _appDbContext.Participants
                .Where(x => x.GelecegiTarih.Date == tomorrow)
                .Select(x => new { x.Email, x.QRCode, x.NameSurname })
                .ToList();

            return data.Select(x => (x.Email, x.QRCode, x.NameSurname)).ToList();
        }


        public async Task<bool> SendQrEmail(string qrCodePath, string toEmail, string participantName)
        {
            try
            {
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", qrCodePath.TrimStart('/'));

                if (!File.Exists(fullPath))
                {
                    Console.WriteLine($"QR Code dosyası bulunamadı: {fullPath}");
                    return false;
                }

                var htmlBody = EmailBody(participantName);

                using var smtpClient = new SmtpClient(_settings.Host)
                {
                    Port = 587,
                    Credentials = new NetworkCredential(_settings.Email, _settings.Password),
                    EnableSsl = true
                };

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(_settings.Email, "Türk Sivil Havacılık Akademisi"),
                    Subject = "Katılımcı için QR Code",
                    Body = htmlBody,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                var qrCodeImage = new LinkedResource(fullPath)
                {
                    ContentId = "QrCodeImage",
                    ContentType = new ContentType("image/png")
                };

                var alternateView = AlternateView.CreateAlternateViewFromString(htmlBody, null, "text/html");
                alternateView.LinkedResources.Add(qrCodeImage);

                mailMessage.AlternateViews.Add(alternateView);

                await smtpClient.SendMailAsync(mailMessage);

                return true; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Mail gönderme hatası: {ex.Message}");
                return false;
            }
        }





        public async Task<bool> SendQrEmailsForTomorrowParticipants()
        {
            var participants = GetEmailsAndQrCodesForTomorrowParticipants();

            if (participants == null || !participants.Any())
            {
                return false; 
            }

            foreach (var participant in participants)
            {
                try
                {
                    bool emailSent = await SendQrEmail(participant.QrCode, participant.Email, participant.NameSurname);

                    if (emailSent)
                    {
                        var katilimci = await _appDbContext.Participants
                            .Where(x => x.QRCode == participant.QrCode)
                            .FirstOrDefaultAsync();

                        if (katilimci != null)
                        {
                            if (string.IsNullOrWhiteSpace(participant.Email) || !IsValidEmail(participant.Email))
                                katilimci.MailAtildiMi = false;
                            else
                                katilimci.MailAtildiMi = true;

                            await _appDbContext.SaveChangesAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Mail gönderme hatası: {ex.Message}");
                }
            }

            return true;
        }



        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }




        public string EmailBody(string participantName)
        {
            return $@"
<html>
    <head>
        <style>
            body {{
                font-family: Arial, sans-serif;
                background-color: #f4f4f9;
                color: #333;
                margin: 0;
                padding: 0;
            }}
            .email-container {{
                max-width: 600px;
                margin: 20px auto;
                padding: 20px;
                background-color: #fff;
                box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
                border-radius: 8px;
            }}
            .header {{
                text-align: center;
                padding: 20px;
                border-radius: 6px;
                background-color: #2f55d4;
            
            }}
            .header h1 {{
                margin: 0;
                font-size: 24px;
                color: #fff;
            }}
            .content {{
                padding: 20px;
                text-align: center;
            }}
            .content p {{
                font-size: 16px;
                margin: 10px 0;
                color:#8492a6;
                text-align: center;
            }}
            .qr-code {{
                margin: 50px 0 0 0;
            }}
            .footer {{
                font-size: 16px;
                color: #999;
                margin-top: 20px;
                background: #f8f9fc;
                padding: 10px;
            }}
            .footer p
            {{
                text-align: center;
            }}
            
            #participant-name{{
                font-size: 30px;
                margin-top: 20px;
                margin-bottom: 30px;
                text-align: center;
                color:#000;
                
            }}
        </style>
    </head>
    <body>
        <div class='email-container'>
            <div class='header'>
                <h1>QR Kodu</h1>
            </div>
            <div class='content'>
                <p id='participant-name'>Merhaba, <strong>{participantName}</strong> </p>
                <p>Aşağıda QR Kodunuz bulunmaktadır. Girişte bulunan ekrana aşağıdaki kodu okutarak binaya giriş yapabilirsiniz.</p>
                <div class='qr-code'>
                    <img src='cid:QrCodeImage' alt='QR Code' style='width: 200px; height: 200px;' />
                </div>
               
            </div>
            <div class='footer'>
                <p>&copy; {DateTime.Now.Year} Training Certificate</p>
            </div>
        </div>
    </body>
</html>";

        }

        public async Task SendResetPasswordEmail(string resetEmailLink, string toEmail)
        {
            var smtpClient = new SmtpClient();
            smtpClient.Host = _settings.Host;
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Port = 587;
            smtpClient.Credentials=new NetworkCredential(_settings.Email, _settings.Password);
            smtpClient.EnableSsl = true;

            var message = new MailMessage();
            message.From=new MailAddress(_settings.Email);
            message.To.Add(toEmail);
            message.Subject = "Şifre Sıfırlama Linki";
            message.Body= @$"<h4> Şifrenizi yenilemek için aşağıdaki linke tıklayınız.
                                </h4>
                                <p>
                                  <a href='{resetEmailLink}'>Şifre Yenileme Linki</a>
                                </p>";
            message.IsBodyHtml = true;
            await smtpClient.SendMailAsync(message);
        }
    }

}
