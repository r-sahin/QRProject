using Microsoft.AspNetCore.Mvc;

namespace QRProject.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

    }
}
