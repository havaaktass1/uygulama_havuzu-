using Microsoft.AspNetCore.Mvc;
using UygulamaHavuzu.Domain.Models;

namespace UygulamaHavuzu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BMIApiController : ControllerBase
    {
        [HttpPost]
        public IActionResult Hesapla([FromBody] VucutKitleEndeksiModel model)
        {
            if (model == null || model.BoyCm <= 0 || model.KiloKg <= 0)
                return BadRequest("Geçerli boy ve kilo giriniz.");

            return Ok(new
            {
                bki = model.BKI.ToString("0.00"),
                sonuc = model.Sonuc
            });
        }
    }
}