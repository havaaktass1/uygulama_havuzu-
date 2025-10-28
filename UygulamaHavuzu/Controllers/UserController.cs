
using Microsoft.AspNetCore.Mvc;
using UygulamaHavuzu.Domain.Entities;
using UygulamaHavuzu.Infrastructure.Context;
using System.Linq;

public class UserController : Controller
{
    private readonly AppDbContext _context;

    public UserController(AppDbContext context)
    {
        _context = context;
    }

    // ➕ Kayıt formunu göster
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // ✅ Kayıt formundan gelen veriyi kaydet
    [HttpPost]
    public IActionResult Register(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Hata = "Kullanıcı adı ve şifre boş olamaz.";
            return View();
        }

        var mevcut = _context.Users.FirstOrDefault(u => u.Username == username);
        if (mevcut != null)
        {
            ViewBag.Hata = "Bu kullanıcı adı zaten kullanılıyor.";
            return View();
        }

        var user = new User
        {
            Username = username,
            Password = password // İleride hash eklenecek
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        ViewBag.Mesaj = "Kayıt başarılı, giriş yapabilirsiniz.";
        return View();
    }

    // 🔐 Giriş formunu göster
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // 🔐 Giriş işlemi
    
    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Hata = "Kullanıcı adı ve şifre boş olamaz.";
            return View();
        }

        var user = _context.Users
            .FirstOrDefault(u => u.Username == username && u.Password == password);

        if (user == null)
        {
            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        // Kullanıcı oturumunu başlat
        HttpContext.Session.SetInt32("userid", user.Id);
        HttpContext.Session.SetString("username", user.Username);

        // Test: Session gerçekten set edildi mi?
        var testId = HttpContext.Session.GetInt32("userid");
        Console.WriteLine("Session test userid: " + testId);

        return RedirectToAction("Index", "Home");
    }

}
