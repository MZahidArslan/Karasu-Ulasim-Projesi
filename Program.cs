using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using uluşaım_sitesi.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı bağlantısı
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// Identity ayarları
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// JSON Döngülerini engellemek için ayar
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

var app = builder.Build();

// Geliştirme aşamasında hata detaylarını görmek için
app.UseDeveloperExceptionPage();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication(); 
app.UseAuthorization();

// Area ve Default Route ayarları
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// --- DİKKAT: EN ÖNEMLİ KISIM BURASI ---
// localhost yerine 0.0.0.0 yazarak tüm ağ kartlarından (Wi-Fi/Hotspot) veri girişine izin veriyoruz.
// Program.cs en alt satırı böyle yap:
app.Run("http://localhost:5039");