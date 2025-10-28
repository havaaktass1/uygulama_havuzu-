using Microsoft.EntityFrameworkCore;
using UygulamaHavuzu.Infrastructure.Context;
using UygulamaHavuzu.Application.Interfaces;   // ITodoService
using UygulamaHavuzu.Infrastructure.Services;  // TodoService

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL veritabanı bağlantısı
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Servisleri DI konteynırına ekle
builder.Services.AddScoped<ITodoService, TodoService>();

// Cache ve Session için gerekli servisler
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax; 
});

// MVC + Razor view desteği
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Ortam ayarları
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();  

app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();