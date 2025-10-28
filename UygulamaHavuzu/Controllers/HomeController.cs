using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UygulamaHavuzu.Domain.Entities;
using UygulamaHavuzu.Models;

namespace UygulamaHavuzu.Controllers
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
            // Session'dan userid al
            var userId = HttpContext.Session.GetInt32("userid");

            // Buraya ekle
            Console.WriteLine("HomeController userId: " + userId);

            // Eğer kullanıcı login değilse, Login sayfasına yönlendir
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }

            var uygulamalar = new List<AppModel>
            {
                new AppModel
                {
                    Name = "Todo App",
                    Description = "Yapılacaklar listesi uygulaması",
                    Route = "/Todo",
                    Icon = "📝",
                    BackgroundColor = "#6c757d",
                    TextColor = "#f8d7da"
                },
                new AppModel
                {
                    Name = "BMI Calculator",
                    Description = "Vücut Kitle İndeksi hesaplayabilirsiniz",
                    Route = "/Vki",
                    Icon = "📏",
                    BackgroundColor = "#a8dadc",
                    TextColor = "#1d3557"
                },
                new AppModel
                {
                    Name = "Weather App",
                    Description = "Hava durumunu görüntüleyin",
                    Route = "/HavaDurumu",
                    Icon = "⛅",
                    BackgroundColor = "#495057",
                    TextColor = "#f8f9fa"
                },
                new AppModel
                {
                    Name = "Random Quotes",
                    Description = "Rastgele özlü sözler",
                    Route = "/Quote",
                    Icon = "💬",
                    BackgroundColor = "#b0c4de",
                    TextColor = "#264653"
                }
            };

            return View(uygulamalar);
        }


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

