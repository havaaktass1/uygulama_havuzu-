using Microsoft.AspNetCore.Mvc;

namespace UygulamaHavuzu.Controllers
{
    public class BMIController : Controller
    {
        [HttpGet("/BMI")]
        public IActionResult Index()
        {
            return View();
        }
    }
}