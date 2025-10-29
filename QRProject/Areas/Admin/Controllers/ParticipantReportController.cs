using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using QRProject.Areas.Admin.Models;
using QRProject.Models;
using System.ComponentModel;

namespace QRProject.Areas.Admin.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    [Area("Admin")]
    public class ParticipantReportController : Controller
    {
        private readonly AppDbContext _context;

        public ParticipantReportController(AppDbContext context)
        {
            _context = context;
        }

        private List<Participant> AllDatas()
        {
            return _context.Participants.Include(x => x.ParticipantEntries)
                .Where(x => x.ParticipantEntries.Any(x => x.GeldiMiGelmediMi == true))
                .ToList();
        }
        private List<Participant> Participant()
        {
            return _context.Participants.ToList();
        }
        public IActionResult Index()
        {
           
            return View();
        }

        [HttpGet]
        public JsonResult GetChartData()
        {
            var participants = AllDatas();
            var katilimci = Participant();
           
            var kurumGroup = participants
                .GroupBy(x => x.Kurumu)
                .Select(x => new { kurum = x.Key, count = x.Count() })
                .ToList();

            var ziyaretSebebiGroup = participants
                .GroupBy(x => x.ZiyaretSebebi)
                .Select(x => new { ziyaretSebebi = x.Key, count = x.Count() })
                .ToList();

            var tarihGroupMonth = participants
                .SelectMany(x => x.ParticipantEntries)
                .GroupBy(x => x.GeldigiTarih.Month)
                .Select(x => new
                {
                    tarih = new DateTime(1, x.Key, 1).ToString("MMMM"),
                    count = x.Count()
                })
                .ToList();

            var tarihGroupYear = participants
                .SelectMany(x => x.ParticipantEntries)
                .GroupBy(x => x.GeldigiTarih.Year) 
                .Select(x => new
                {
                  tarih = x.Key.ToString(), 
                  count = x.Count()
                })
                .ToList();

            var allParticipants = participants.SelectMany(x => x.ParticipantEntries).Count();
            var expectedToArriveParticipant = katilimci.Where(x => x.QRCode != "default").Count();
            var busiestDay = participants.SelectMany(x => x.ParticipantEntries)
                .GroupBy(x => x.GeldigiTarih.ToString("dd MMMM yyyy"))
                .OrderByDescending(x => x.Count())
                .Select(x => new
                {
                    tarih=x.Key,
                    count=x.Count()
                }).FirstOrDefault();

            return Json(new
            {
                success = true,
                kurumData = kurumGroup,
                ziyaretSebebiData = ziyaretSebebiGroup,
                tarihMonthData = tarihGroupMonth,
                tarihYearData=tarihGroupYear,
                allParticipant=allParticipants,
                expectedToArrive=expectedToArriveParticipant,
                busiestDayParticipant=busiestDay
            });
        }

        [HttpPost]
        public async Task<IActionResult> GenerateQrCode()
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Bir hata oluştu..."
                });
            }

            var qrCodeId=Guid.NewGuid();
            string qrCodeFileName = $"{qrCodeId}.png";
            string qrCodeFolderPath=Path.Combine(Directory.GetCurrentDirectory(), "wwwroot","img","generateQrCode");
            if(!Directory.Exists(qrCodeFolderPath))
            {
                Directory.CreateDirectory(qrCodeFolderPath);
            }

            var qrCodeFilePath = Path.Combine(qrCodeFolderPath, qrCodeFileName);
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(qrCodeId.ToString(),QRCodeGenerator.ECCLevel.Q);

            var qrCodeImage = new PngByteQRCode(qrCodeData);
            var qrCodeBytes = qrCodeImage.GetGraphic(20);

            await System.IO.File.WriteAllBytesAsync(qrCodeFilePath, qrCodeBytes);

            return View();
        }


    }
}
