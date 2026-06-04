using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using uluşaım_sitesi.Data;
using uluşaım_sitesi.Models;

namespace uluşaım_sitesi.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetStops()
    {
        var stops = await _context.Duraklar
            .OrderBy(d => d.SiraNo)
            .Select(d => new 
            {
                id = d.Id,
                ad = d.Ad,
                enlem = d.Enlem,
                boylam = d.Boylam,
                siraNo = d.SiraNo
            })
            .ToListAsync();
        return Json(stops);
    }

    [HttpGet]
    public async Task<IActionResult> GetStopDetails(int id)
    {
        Console.WriteLine($"GetStopDetails çağrıldı. ID: {id}");
        try 
        {
            var stopEntity = await _context.Duraklar.FindAsync(id);

            if (stopEntity == null) 
            {
                return NotFound(new { error = "Durak bulunamadı" });
            }

            var safeStop = new 
            {
                id = stopEntity.Id,
                ad = stopEntity.Ad,
                enlem = stopEntity.Enlem,
                boylam = stopEntity.Boylam,
                siraNo = stopEntity.SiraNo
            };

            // İlişkili hatları çekiyoruz
             var dbHatlar = await _context.HatDuraklar
                 .Where(hd => hd.DurakId == id)
                 .Include(hd => hd.Hat)
                 .Select(hd => new {
                     id = hd.Hat.Id,
                     ad = hd.Hat.Ad,
                     guzergahBilgisi = hd.Hat.GuzergahBilgisi
                 })
                 .ToListAsync();

            return Json(new {
                durak = safeStop,
                hatlar = dbHatlar
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"HATA OLUŞTU: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }


    public async Task<IActionResult> Index()
    {
        var sliders = await _context.Sliders.OrderBy(s => s.SiraNo).ToListAsync();
        var duyurular = await _context.Duyurular.OrderByDescending(d => d.Tarih).Take(5).ToListAsync();
        var haberler = await _context.Haberler.OrderByDescending(h => h.Tarih).Take(4).ToListAsync();
        
        ViewBag.Sliders = sliders;
        ViewBag.Duyurular = duyurular;
        ViewBag.Haberler = haberler;

        return View();
    }

    public IActionResult Duraklar()
    {
        return View();
    }

    public async Task<IActionResult> Hatlar()
{
    var hats = await _context.Hatlar
        .Include(h => h.HatDuraklar!) // Başına veya sonuna '!' ekleyerek null olmayacağını garanti et
        .ThenInclude(hd => hd.Durak)
        .ToListAsync();
    return View(hats);
}
    public async Task<IActionResult> OtobusSaatleri()
    {
        var hats = await _context.Hatlar
            .Include(h => h.HatSeferSaatleri)
            .OrderBy(h => h.Ad) // Hattın adına veya numarasına göre sırala
            .ToListAsync();
        return View(hats);
    }

   public async Task<IActionResult> OtobusumNerede()
{
    // Veritabanındaki hatları alıp View'a gönderiyoruz
    var hats = await _context.Hatlar.OrderBy(h => h.Ad).ToListAsync();
    return View(hats);
}
    public IActionResult NasilGiderim()
    {
        return View();
    }

    public async Task<IActionResult> UcretTarifesi()
    {
        return View(await _context.Ucretler.ToListAsync());
    }

    public IActionResult Iletisim()
    {
        return View();
    }

    public IActionResult Harita(int? hat)
    {
        // View renders the map. 
        // 'hat' parameter can be used for filtering in future dynamic implementations.
        return View();
    }

    public IActionResult Haber(int id)
    {
        // Maps to Views/Home/Haber1.cshtml, Haber2.cshtml, etc.
        return View("Haber" + id);
    }
public IActionResult TumHaberler()
{
    // Veritabanındaki tüm haberleri tarihe göre yeniden eskiye çekiyoruz
    var haberler = _context.Haberler.OrderByDescending(x => x.Tarih).ToList();
    return View(haberler);
}

public IActionResult TumDuyurular()
{
    // Veritabanındaki tüm duyuruları tarihe göre yeniden eskiye çekiyoruz
    var duyurular = _context.Duyurular.OrderByDescending(x => x.Tarih).ToList();
    return View(duyurular);
}
    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult DebugDurak()
    {
        var stops = _context.Duraklar.OrderBy(d => d.SiraNo).Take(5).ToList();
        return Json(stops);
    }

    [HttpGet]
    public async Task<IActionResult> FindRoute(int fromStopId, int toStopId)
    {
        // Kesişen hatları bul
        var routeLinesQuery = await _context.HatDuraklar
            .Where(hd => hd.DurakId == fromStopId)
            .Join(_context.HatDuraklar.Where(hd => hd.DurakId == toStopId),
                from => from.HatId,
                to => to.HatId,
                (from, to) => new { from, to })
            // Başlangıç durağı varış durağından önce olanları alıyoruz. 
            // Eski verilerde SiraNo 0 kaydedilmiş olabileceği için fallback ekliyoruz.
            .Where(x => (x.from.SiraNo < x.to.SiraNo || (x.from.SiraNo == 0 && x.to.SiraNo == 0)) && x.from.DonusMu == x.to.DonusMu)
            .Select(x => new
            {
                HatId = x.from.HatId,
                HatAd = x.from.Hat.Ad,
                GuzergahBilgisi = x.from.Hat.GuzergahBilgisi,
                DonusMu = x.from.DonusMu,
                FromSiraNo = x.from.SiraNo,
                ToSiraNo = x.to.SiraNo
            })
            .Distinct()
            .ToListAsync();

        var result = new List<object>();

        foreach(var route in routeLinesQuery)
        {
            var waypoints = new List<object>();

            // Eğer SiraNo veritabanında düzenli olarak işlenmişse, doğrudan aralığı çekiyoruz.
            if (route.FromSiraNo > 0 && route.ToSiraNo > 0 && route.FromSiraNo < route.ToSiraNo)
            {
                var intermediateStops = await _context.HatDuraklar
                    .Where(hd => hd.HatId == route.HatId 
                              && hd.DonusMu == route.DonusMu
                              && hd.SiraNo >= route.FromSiraNo 
                              && hd.SiraNo <= route.ToSiraNo)
                    .OrderBy(hd => hd.SiraNo)
                    .Include(hd => hd.Durak)
                    .Select(hd => new {
                        lat = hd.Durak.Enlem,
                        lng = hd.Durak.Boylam,
                        ad = hd.Durak.Ad
                    })
                    .ToListAsync();
                
                waypoints.AddRange(intermediateStops);
            }
            else 
            {
                // SiraNo girilmemiş (0) kayıtlar için veritabanındaki kayıt sırasını (rowid order) baz alıyoruz.
                // EF Core 'Include' işlemi raw sql ile çalışabilir.
                var allStops = await _context.HatDuraklar
                    .FromSqlInterpolated($"SELECT * FROM HatDuraklar ORDER BY rowid")
                    .Where(hd => hd.HatId == route.HatId && hd.DonusMu == route.DonusMu)
                    .Include(hd => hd.Durak)
                    .ToListAsync();

                int startIndex = allStops.FindIndex(hd => hd.DurakId == fromStopId);
                int endIndex = allStops.FindIndex(hd => hd.DurakId == toStopId);

                // StartIndex, EndIndex'ten küçükse gidiş yönüyle eşleşir.
                if (startIndex != -1 && endIndex != -1)
                {
                    // Eğer ters yönde seçilmişse (kullanıcı güzergah üzerindeki dönüş yolunu bulmak istiyorsa)
                    // Sırayı otomatik düzelt
                    if (startIndex > endIndex) {
                        var temp = startIndex;
                        startIndex = endIndex;
                        endIndex = temp;
                    }

                    var intermediateStops = allStops
                        .Skip(startIndex)
                        .Take(endIndex - startIndex + 1)
                        .Select(hd => new {
                            lat = hd.Durak.Enlem,
                            lng = hd.Durak.Boylam,
                            ad = hd.Durak.Ad
                        })
                        .ToList();

                    // Çok fazla durak rotayı patlatabilir (OSRM limiti), aşırı durak varsa sadece en önemli virajları kırpabiliriz 
                    // Ancak şimdilik hepsini ekliyoruz.
                    waypoints.AddRange(intermediateStops);
                }
            }

            result.Add(new {
                lineId = route.HatId,
                lineName = route.HatAd,
                routeInfo = route.GuzergahBilgisi,
                waypoints = waypoints
            });
        }

        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetRouteStops(int hatId, bool donusMu)
    {
        var stops = await _context.HatDuraklar
            .Where(hd => hd.HatId == hatId && hd.DonusMu == donusMu)
            .OrderBy(hd => hd.SiraNo)
            .Select(hd => new {
                lat = hd.Durak.Enlem,
                lng = hd.Durak.Boylam,
                ad = hd.Durak.Ad
            })
            .ToListAsync();
            
        return Json(stops);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
