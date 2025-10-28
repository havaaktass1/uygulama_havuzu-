using Microsoft.AspNetCore.Mvc;

namespace UygulamaHavuzu.Controllers
{
    public class VkiController : Controller
    {
        [HttpGet("/Vki")]
        public IActionResult Index()
        {
            return View();
        }
    }
}