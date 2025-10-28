using Microsoft.AspNetCore.Mvc;
using UygulamaHavuzu.Domain.Models;

namespace UygulamaHavuzu.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuoteApiController : ControllerBase
    {
        private static readonly List<QuoteModel> quotes = new()
        {
            new QuoteModel { Text = "Kendini bilmek, tüm bilgeliğin başlangıcıdır.", Yazar = "Aristoteles" },
            new QuoteModel { Text = "Sorgulanmayan yaşam yaşanmaya değer değildir.", Yazar = "Sokrates" },
            new QuoteModel { Text = "Ne kadar bilirsen bil, söylediklerin karşındakinin anlayabileceği kadardır. ", Yazar= " Mevlana" },
            new QuoteModel { Text = "Büyük fikirleri düşünenler büyük hatalar yaparlar.", Yazar = "Martin Heidegger" },
            new QuoteModel { Text = "Uzun bir yolculuk tek bir adımla başlar.", Yazar = "Konfüçyüs" },
            new QuoteModel { Text = "Zeki adamlar söyleyecek bir şeyleri olduğu için konuşurlar. Aptallar, konuşmaları gerektiği için.", Yazar = "Platon " },
            new QuoteModel { Text = "Merak bir filozofun en düşkün olduğu şeydir. Çünkü felsefenin bundan başka bir başlangıcı yoktur.", Yazar = "Platon " },
            new QuoteModel { Text = "İnsan “ne ise o olmayı” reddeden tek yaratıktır.", Yazar = " Albert Camus" },
            new QuoteModel { Text = "Aynı nehirde iki kere yıkanılmaz", Yazar = "Heraklit" },
            new QuoteModel { Text = "İyi veya kötü insan diye bir şey yoktur. İnsanlar iyi veya kötü olmayı düşünceleriyle belirlerler. ", Yazar = "William Shakespeare" },
            new QuoteModel { Text = "Kaygı özgürlüğün sersemliğidir.", Yazar = " Søren Kierkegaar" },
            new QuoteModel { Text = "Bir kimsenin düşüncesini açıklayamaması köleliktir.", Yazar= "Euripides" }
        };

        [HttpGet]
        public IActionResult GetRandomQuote()
        {
            var random = new Random();
            var quote = quotes[random.Next(quotes.Count)];
            return Ok(quote);
        }
    }
}