using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Uplug.Models;

namespace Uplug.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("about-us")]
        public IActionResult About()
        {
            return View();
        }

        [Route("soluions")]
        public IActionResult Solutions()
        {
            return View();
        }

        [Route("partner-with-us")]
        public IActionResult PartnerWithUs()
        {
            return View();
        }
        [Route("privacy-policy")]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
