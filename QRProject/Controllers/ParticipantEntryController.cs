using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using QRProject.Areas.Admin.Models;
using QRProject.Models;
using QRProject.ViewModels;

namespace QRProject.Controllers
{

    public class ParticipantEntryController : Controller
    {
        private readonly AppDbContext _context;

        public ParticipantEntryController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult CheckQRCode(Guid id)
        {
            var participant = _context.Participants
                .FirstOrDefault(p => p.ParticipantId == id);

            var participantEntry = _context.ParticipantEntries.FirstOrDefault(x => x.ParticipantId == id);

            if (participantEntry != null)
            {
                return RedirectToAction("ErrorPage", "ParticipantEntry", new { message = "Zaten giriş yapılmış!" });
            }

            if (participant == null)
            {
                return RedirectToAction("ErrorPage", "ParticipantEntry", new { message = "Lütfen danışmaya başvurun." });
            }

            if (participant!.GelecegiTarih.Date == DateTime.Now.Date)
            {
                var entry = new ParticipantEntry
                {
                    ParticipantEntryId = Guid.NewGuid(),
                    ParticipantId = participant!.ParticipantId!.Value,
                    GeldiMiGelmediMi = true,
                    GeldigiTarih = DateTime.Now
                };
                _context.ParticipantEntries.Add(entry);
                _context.SaveChanges();

                return Json(new { success = true, message = participant.NameSurname });
            }
            else
            {
                return RedirectToAction("ErrorPage", "ParticipantEntry", new { message = "Bugün giriş yapma hakkınız yok." });
            }
        }


        public async Task<IActionResult> WelcomePage(Guid id)
        {
            var participant = await _context.Participants
                .Include(x => x.ParticipantEntries)
                .FirstOrDefaultAsync(p => p.ParticipantId == id);

            if (participant == null)
                return NotFound("Kullanıcı bulunamadı");

            var WelcomePageViewModel = new WelcomePageViewModel()
            {
                NameSurname = MaskName(participant.NameSurname),
                Kurumu = participant!.Kurumu,
                GirisSaati = participant!.ParticipantEntries!.FirstOrDefault()!.GeldigiTarih
            };

            return View(WelcomePageViewModel);
        }

        private string MaskName(string nameSurname)
        {
            var parts = nameSurname.Split(' ');
            var maskedParts = parts.Select(part => MaskString(part)).ToList();
            return string.Join(" ", maskedParts);
        }

        private string MaskString(string input)
        {
            if (string.IsNullOrEmpty(input) || input.Length <= 3)
                return input;

            var visiblePart = input.Substring(0, 3); 
            var hiddenPart = new string('*', input.Length - 3);
            return visiblePart + hiddenPart;
        }


        public IActionResult ErrorPage(string message)
        {
            return View("ErrorPage", message);
        }




        [HttpPost]
        public async Task<IActionResult> GenerateQrCode()
        {
            var qrCodeFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "generateQrCode");
            if (!Directory.Exists(qrCodeFolderPath))
            {
                Directory.CreateDirectory(qrCodeFolderPath);
            }

            var qrId = Guid.NewGuid().ToString(); 
            var qrCodeFileName = $"{qrId}.png";
            var qrCodeFilePath = Path.Combine(qrCodeFolderPath, qrCodeFileName);

            var redirectUrl = Url.Action("CheckParticipant", "ParticipantEntry", null, Request.Scheme);

            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(redirectUrl, QRCodeGenerator.ECCLevel.Q);
            var qrCodeImage = new PngByteQRCode(qrCodeData);
            var qrCodeBytes = qrCodeImage.GetGraphic(20);

            await System.IO.File.WriteAllBytesAsync(qrCodeFilePath, qrCodeBytes);
            string qrCodeDbPath = $"/img/generateQrCode/{qrCodeFileName}";

            var qrCode = new QrCode()
            {
                QrCodeId = Guid.NewGuid(),
                QRCodeFilePath = qrCodeDbPath,
                CreatedDate = DateTime.Now
            };

            await _context.AddAsync(qrCode);
            await _context.SaveChangesAsync();

            return Json(new { qrCodePath = qrCodeDbPath });
        }


        [HttpGet]
        public IActionResult CheckParticipant()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CheckParticipant(CheckParticipantViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (string.IsNullOrEmpty(model.TCKimlikNo))
            {
                ViewBag.ErrorMessage = "Lütfen T.C. Kimlik No giriniz.";
                return View(model);
            }

            var participants = await _context.Participants.ToListAsync();
            bool tcExists = false;

            foreach (var participant in participants)
            {
                try
                {
                    string decryptedTC = EncryptionHelper.Decrypt(participant.TCKimlikNo);

                    if (decryptedTC == model.TCKimlikNo)
                    {
                        tcExists = true;

                        
                        var existingEntry = await _context.ParticipantEntries
                            .FirstOrDefaultAsync(pe => pe.ParticipantId == participant.ParticipantId
                                                       && pe.GeldiMiGelmediMi == true
                                                       && pe.GeldigiTarih.Date == participant.GelecegiTarih.Date);

                        if (existingEntry != null)
                        {
                           
                            ViewData["ErrorMessage"] = "Giriş zaten yapılmış!";
                            return View(model);
                        }
                        else if (participant.GelecegiTarih.Date == DateTime.Now.Date)
                        {
                            
                            var participantEntry = new ParticipantEntry()
                            {
                                GeldigiTarih = DateTime.Now,
                                GeldiMiGelmediMi = true,
                                ParticipantEntryId = Guid.NewGuid(),
                                ParticipantId = (Guid)participant.ParticipantId
                            };

                            await _context.ParticipantEntries.AddAsync(participantEntry);
                            await _context.SaveChangesAsync();

                            ViewData["SuccessMessage"] = "Giriş başarılı, yönlendiriliyorsunuz...";
                            return View(model);
                        }
                        else
                        {
                            
                            ViewData["ErrorMessage"] = "Bugün için geçerli bir giriş hakkınız bulunmamaktadır.";
                            return View(model);
                        }
                    }
                }
                catch
                {
                    continue;
                }
            }


            if (tcExists)
            {
                ViewData["ErrorMessage"] = "Bugün için geçerli bir giriş hakkınız bulunmamaktadır.";
            }
            else
            {
                ViewData["ErrorMessage"] = "T.C. Kimlik No bulunamadı.";
            }

            return View(model);
        }








    }



}

