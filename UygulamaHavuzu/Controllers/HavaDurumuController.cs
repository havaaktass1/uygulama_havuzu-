using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using UygulamaHavuzu.Domain.Entities;
using System.Collections.Generic;
using System;

namespace UygulamaHavuzu.Controllers
{
    public class HavaDurumuController : Controller
    {
        private readonly string apiAnahtari = "6fa6273f392115901292fb8a45c436f7";

        [HttpGet("/HavaDurumu")]
        public async Task<IActionResult> Index()
        {
            var sehirler = new[] { "İstanbul", "Ankara", "Sakarya", "Trabzon" };
            var sabitSehirler = new List<HavaDurumuModel>();

            using var istemci = new HttpClient();

            foreach (var sehir in sehirler)
            {
                try
                {
                    var url = $"https://api.openweathermap.org/data/2.5/weather?q={sehir}&appid={apiAnahtari}&units=metric&lang=tr";
                    var yanit = await istemci.GetStringAsync(url);
                    dynamic veri = JsonConvert.DeserializeObject(yanit);

                    sabitSehirler.Add(new HavaDurumuModel
                    {
                        SehirAdi = veri.name,
                        UlkeKodu = veri.sys.country,
                        Sicaklik = veri.main.temp,
                        Aciklama = veri.weather[0].description,
                        RuzgarHizi = veri.wind.speed,
                        Nem = veri.main.humidity,
                        IkonKodu = veri.weather[0].icon,
                        Gundogumu = DateTimeOffset.FromUnixTimeSeconds((long)veri.sys.sunrise).LocalDateTime
                    });
                }
                catch (Exception)
                {
                   
                    sabitSehirler.Add(new HavaDurumuModel
                    {
                        SehirAdi = sehir,
                        Aciklama = "Veri alınamadı",
                        Sicaklik = 0,
                        IkonKodu = "01d",
                        UlkeKodu = "",
                        RuzgarHizi = 0,
                        Nem = 0,
                        Gundogumu = DateTime.Now
                    });
                }
            }

            ViewBag.SabitSehirler = sabitSehirler;

            return View();
        }

        [HttpPost("/HavaDurumu/HavaGetir")]
        public async Task<IActionResult> HavaGetir(string sehir)
        {
            using var istemci = new HttpClient();

            try
            {
                var url = $"https://api.openweathermap.org/data/2.5/weather?q={sehir}&appid={apiAnahtari}&units=metric&lang=tr";
                var yanit = await istemci.GetStringAsync(url);
                dynamic veri = JsonConvert.DeserializeObject(yanit);

                var model = new HavaDurumuModel
                {
                    SehirAdi = veri.name,
                    UlkeKodu = veri.sys.country,
                    Sicaklik = veri.main.temp,
                    Aciklama = veri.weather[0].description,
                    RuzgarHizi = veri.wind.speed,
                    Nem = veri.main.humidity,
                    IkonKodu = veri.weather[0].icon,
                    Gundogumu = DateTimeOffset.FromUnixTimeSeconds((long)veri.sys.sunrise).LocalDateTime
                };

                return PartialView("_HavaKartPartial", model);
            }
            catch (Exception)
            {
                return Content("<div style='color:red; text-align:center;'>Hava durumu verisi alınamadı. Lütfen geçerli bir şehir adı giriniz.</div>");
            }
        }
    }
}
