using MessagePack;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using OfficeOpenXml;
using QRCoder;
using QRProject.Areas.Admin.Models;
using QRProject.Areas.Admin.QrCode;
using QRProject.Models;
using QRProject.Services;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace QRProject.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
   
    public class ParticipantController : Controller
    {

        private readonly AppDbContext _context;
        private readonly EmailService _emailService;
        public ParticipantController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [Authorize(Roles = "SuperAdmin,Admin")]
        [HttpGet]
        public IActionResult ImportParticipants()
        {
            return View();
        }
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> ImportParticipants(ParticipantImportViewModel model)
        {
            try
            {
                if (model.ExcelFile != null && model.ExcelFile.Length > 0)
                {
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    var participants = new List<Participant>();
                    string qrFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "qr");

                    if (!Directory.Exists(qrFolderPath))
                    {
                        Directory.CreateDirectory(qrFolderPath);
                    }

                    using (var stream = new MemoryStream())
                    {
                        await model.ExcelFile.CopyToAsync(stream);
                        using (var package = new ExcelPackage(stream))
                        {
                            var worksheet = package.Workbook.Worksheets[0];
                            var rowCount = worksheet.Dimension.Rows;

                            for (int row = 2; row <= rowCount; row++)
                            {
                                var email = worksheet.Cells[row, 2]?.Text?.Trim();
                                if (string.IsNullOrWhiteSpace(email))
                                {
                                    continue;
                                }

                                var participantId = Guid.NewGuid();
                                string qrCodeFileName = $"{participantId}.png";
                                string qrCodeFilePath = Path.Combine(qrFolderPath, qrCodeFileName);
                                var qrGenerator = new QRCodeGenerator();
                                var qrCodeData = qrGenerator.CreateQrCode(participantId.ToString(), QRCodeGenerator.ECCLevel.Q);
                                var qrCodeImage = new PngByteQRCode(qrCodeData);
                                var qrCodeBytes = qrCodeImage.GetGraphic(20);

                                await System.IO.File.WriteAllBytesAsync(qrCodeFilePath, qrCodeBytes);

                                string qrCodeDbPath = $"/img/qr/{qrCodeFileName}";
                                var tcKimlikNo = worksheet.Cells[row, 5].GetValue<string>()?.Trim();

                                string encryptedTC = EncryptionHelper.Encrypt(tcKimlikNo ?? "");

                                var participant = new Participant
                                {
                                    ParticipantId = participantId,
                                    TCKimlikNo = encryptedTC,
                                    NameSurname = worksheet.Cells[row, 1]?.Text?.Trim(),
                                    Email = email,
                                    ZiyaretSebebi = worksheet.Cells[row, 3]?.Text?.Trim(),
                                    Kurumu = worksheet.Cells[row, 4]?.Text?.Trim(),
                                    GelecegiTarih = model.ComingDate.Date,
                                    QRCode = qrCodeDbPath
                                };

                                participants.Add(participant);
                            }
                        }
                    }

                    await _context.Participants.AddRangeAsync(participants);
                    await _context.SaveChangesAsync();

                    return Json(new
                    {
                        success = true,
                        message = "Katılımcılar başarıyla eklendi!",
                        redirect = Url.Action("ParticipantList", "Participant")
                    });
                }

                return Json(new
                {
                    success = false,
                    message = "Yükleme işlemi başarısız. Excel dosyası boş olabilir."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Hata: " + ex.Message
                });
            }
        }


        [HttpGet]
        public async Task<IActionResult> ParticipantList(int? ay, int? gun, int? yil)
        {
            ay ??= DateTime.Today.Month;
            gun ??= DateTime.Today.Day;
            yil ??= DateTime.Today.Year;

            var participants = await _context.Participants
                .Where(x => x.GelecegiTarih.Month == ay && x.GelecegiTarih.Year == yil && x.GelecegiTarih.Day == gun)
                .ToListAsync();

            var selectedDate = new DateTime(yil.Value, ay.Value, gun.Value).ToString("dd MMMM yyyy");
            ViewBag.selectedDate = selectedDate;
            if (!participants.Any())
            {
                ViewBag.Message = $"{selectedDate} tarihine ait bir katılımcı bulunamadı!";

            }

            var data = participants.Select(x => new KatilimciViewModel()
            {
                Id = (Guid)x.ParticipantId,
                AdSoyad = x.NameSurname,
                Email = x.Email,
                GirisTarihi = x.GelecegiTarih,
                Kurumu = x.Kurumu,
                ZiyaretSebebi = x.ZiyaretSebebi,
                MailGöderildiMi = x.MailAtildiMi,
                QrCode = x.QRCode
            }).ToList();



            var filterViewModel = new FilterViewModel()
            {
                Ay = ay,
                Gun = gun,
                yil = yil,
                Participants = data
            };
            return View(filterViewModel);
        }



        [HttpGet]
        public async Task<IActionResult> GetValueFalseToMailSend()
        {
            var datas = await _context.Participants
                                      .Where(x => x.MailAtildiMi == false &&x.GelecegiTarih==DateTime.Now.AddDays(1).Date)
                                      .Select(x => new
                                      {
                                          id = x.ParticipantId,
                                          name = x.NameSurname
                                      })
                                      .ToListAsync();

            if (!datas.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Mail atılmamış kullanıcı bulunamadı!"
                });
            }

            return Json(new
            {
                success = true,
                data = datas
            });
        }



        [HttpPost]
        public async Task<IActionResult> ManuelLogin([FromBody] ParticipantEntryModel model)
        {
            if (model.Id == Guid.Empty)
                return Json(new { success = false, message = "Geçersiz Id!" });

            var participant = await _context.ParticipantEntries.FirstOrDefaultAsync(x => x.ParticipantId == model.Id);

            if (participant != null)
            {
                return Json(new { success = false, message = "Zaten Giriş Yapılmış" });
            }

            var newManuelLogin = new ParticipantEntry()
            {
                GeldiMiGelmediMi = true,
                ParticipantId = model.Id,
                ParticipantEntryId = Guid.NewGuid(),
                GeldigiTarih = DateTime.Now
            };

            await _context.ParticipantEntries.AddAsync(newManuelLogin);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> CreateParticipantEntry([FromBody] ZiyaretciViewModel model)
        {
            try
            {
                if (model == null || string.IsNullOrEmpty(model.NameSurname) || string.IsNullOrEmpty(model.Kurumu))
                {
                    return Json(new { success = false, message = "Eksik bilgiler mevcut veya model null." });
                }

                var Id = Guid.NewGuid();
                var newZiyaretci = new Participant()
                {
                    GelecegiTarih = model.GeldigiTarih,
                    ParticipantId = Id,
                    Kurumu = model.Kurumu,
                    Email = "default",
                    QRCode = "default",
                    ZiyaretSebebi = "Ziyaret",
                    NameSurname = model.NameSurname,
                    TCKimlikNo="default"
                };

                await _context.Participants.AddAsync(newZiyaretci);

                var newZiyaretciGiris = new ParticipantEntry()
                {
                    ParticipantId = Id,
                    GeldiMiGelmediMi = true,
                    ParticipantEntryId = Guid.NewGuid(),
                    GeldigiTarih = model.GeldigiTarih,
                    
                };

                await _context.ParticipantEntries.AddAsync(newZiyaretciGiris);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Ziyaretçi başarıyla eklendi." });
            }
            catch (DbUpdateException ex)
            {
                var innerMessage = ex.InnerException?.Message;
                return Json(new
                {
                    success = false,
                    message = $"Sunucu hatası: {ex.Message} | Inner: {innerMessage}"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Genel Hata: {ex.Message}"
                });
            }

        }


        [HttpPost]
        public IActionResult DeleteParticipant([FromBody] ParticipantEntryModel model)
        {

            var participant = _context.Participants.Find(model.Id);
            if (participant == null)
            {
                return Json(new { success = false, message = "Katılımcı bulunamadı." });
            }

            _context.Participants.Remove(participant);
            _context.SaveChanges();

            return Json(new { success = true, message = "Katılımcı başarıyla silindi." });

        }


        [HttpGet]
        public async Task<IActionResult> GetParticipantStatistic(int? ay, int? gun, int? yil)
        {
            ay ??= DateTime.Today.Month;
            gun ??= DateTime.Today.Day;
            yil ??= DateTime.Today.Year;

            var participantByKurumu = await _context.Participants
                .Where(x => x.GelecegiTarih.Year == yil && x.GelecegiTarih.Month == ay && x.GelecegiTarih.Day == gun)
                .GroupBy(x => x.Kurumu)
                .Select(x => new { Kurumu = x.Key, KurumuToplamı = x.Count() })
                .ToListAsync();

            var participantByZiyaretSebebi = await _context.Participants
                .Where(x => x.GelecegiTarih.Year == yil && x.GelecegiTarih.Month == ay && x.GelecegiTarih.Day == gun)
                .GroupBy(x => x.ZiyaretSebebi)
                .Select(x => new { ZiyaretSebebi = x.Key, ZiyaretSebebiToplam = x.Count() })
                .ToListAsync();

            var totalParticipant = await _context.Participants
                .Where(x => x.GelecegiTarih.Year == yil && x.GelecegiTarih.Month == ay && x.GelecegiTarih.Day == gun)
                .CountAsync();

            return Ok(new
            {
                kurumuToplamı = participantByKurumu,
                ziyaretSebebiToplam = participantByZiyaretSebebi,
                totalParticipant
            });

        }


        [HttpGet]
        public async Task<IActionResult> SuccessLogin(int? ay, int? gun, int? yil)
        {

            var participants = await _context.ParticipantEntries.Where(x => x.GeldigiTarih.Month == ay && x.GeldigiTarih.Year == yil && x.GeldigiTarih.Day == gun)
                .Join(_context.Participants, entry => entry.ParticipantId, participant => participant.ParticipantId,
                (entry, participant) => new SuccessLoginViewModel
                {
                    NameSurname = participant.NameSurname,
                    Kurumu = participant.Kurumu,
                    GeldigiTarih = entry.GeldigiTarih,
                    ZiyaretSebebi = participant.ZiyaretSebebi,
                    Email = participant.Email

                }).ToListAsync();
            var selectedDate = new DateTime(yil!.Value, ay!.Value, gun!.Value).ToString("dd MMMM yyyy");
            ViewBag.selectedDate = selectedDate;

            ViewBag.Gun = gun;
            ViewBag.Ay = ay;
            ViewBag.Yıl = yil;

            return View(participants);
        }


        [HttpPost]
        public async Task<IActionResult> SendMailForTomorrowParticipants()
        {
            try
            {
                var result = await _emailService.SendQrEmailsForTomorrowParticipants();

                if (!result)
                {
                    return Json(new { success = false, message = "Yarın için gelecek katılımcı bulunmamaktadır. Mail gönderilmedi." });
                }

                return Json(new { success = true, message = "Mail gönderme işlemi başarılı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Mail gönderimi sırasında hata oluştu: {ex.Message}" });
            }
        }


        [HttpPost]
        public async Task<IActionResult> SendEmailsToSelectedUsers([FromBody] SendMailViewModel model)
        {
            if (model.UserIds == null || model.UserIds.Count == 0)
            {
                return BadRequest(new { success = false, message = "Hiçbir kullanıcı seçilmedi." });
            }

            
            var participants = await _context.Participants
                .Where(p => model.UserIds.Contains(p.ParticipantId!.Value) && p.MailAtildiMi == false && p.GelecegiTarih == DateTime.Now.AddDays(1).Date)
                .ToListAsync();

            if (participants.Count == 0)
            {
                return BadRequest(new { success = false, message = "Seçilen kullanıcılar bulunamadı." });
            }

            foreach (var participant in participants)
            {
                try
                {
                    await _emailService.SendQrEmail(participant.QRCode, participant.Email, participant.NameSurname);
                    participant.MailAtildiMi = true;
                }
                catch (Exception ex)
                {
                    return BadRequest(new { success = false, message = $"Mail gönderirken hata oluştu: {ex.Message}" });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Seçili kullanıcılara e-posta gönderildi." });
        }







    }
}
