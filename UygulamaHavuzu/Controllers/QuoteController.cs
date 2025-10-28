using Microsoft.AspNetCore.Mvc;

namespace UygulamaHavuzu.Controllers
{
    public class QuoteController : Controller
    {
        [HttpGet("/Quote")]
        public IActionResult Index()
        {
            return View();
        }
    }
}