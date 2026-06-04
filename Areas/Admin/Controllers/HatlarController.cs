using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using uluşaım_sitesi.Data;
using uluşaım_sitesi.Models;

namespace uluşaım_sitesi.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HatlarController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HatlarController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Hatlar.ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.TumDuraklar = await _context.Duraklar.OrderBy(d => d.Ad).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Hat hat, string orderedDuraklarGidis, string orderedDuraklarDonus)
        {
            if (ModelState.IsValid)
            {
                _context.Add(hat);
                await _context.SaveChangesAsync();

                // GİDİŞ yönünü işle
                if (!string.IsNullOrEmpty(orderedDuraklarGidis))
                {
                    var gidisIds = orderedDuraklarGidis.Split(',').Select(int.Parse).ToList();
                    for (int i = 0; i < gidisIds.Count; i++)
                    {
                        _context.HatDuraklar.Add(new HatDurak 
                        { 
                            HatId = hat.Id, 
                            DurakId = gidisIds[i],
                            DonusMu = false,
                            SiraNo = i + 1
                        });
                    }
                }

                // DÖNÜŞ yönünü işle
                if (!string.IsNullOrEmpty(orderedDuraklarDonus))
                {
                    var donusIds = orderedDuraklarDonus.Split(',').Select(int.Parse).ToList();
                    for (int i = 0; i < donusIds.Count; i++)
                    {
                        _context.HatDuraklar.Add(new HatDurak 
                        { 
                            HatId = hat.Id, 
                            DurakId = donusIds[i],
                            DonusMu = true,
                            SiraNo = i + 1
                        });
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.TumDuraklar = await _context.Duraklar.OrderBy(d => d.Ad).ToListAsync();
            return View(hat);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hat = await _context.Hatlar.FindAsync(id);
            if (hat == null) return NotFound();

            // Tüm durakları çek (İsim sırasına göre)
            ViewBag.TumDuraklar = await _context.Duraklar.OrderBy(d => d.Ad).ToListAsync();

            // GİDİŞ yönü durakları (DonusMu = false)
            ViewBag.SeciliDuraklarGidis = await _context.HatDuraklar
                .Where(hd => hd.HatId == id && !hd.DonusMu)
                .OrderBy(hd => hd.SiraNo)
                .Select(hd => hd.DurakId)
                .ToListAsync();

            // DÖNÜŞ yönü durakları (DonusMu = true)
            ViewBag.SeciliDuraklarDonus = await _context.HatDuraklar
                .Where(hd => hd.HatId == id && hd.DonusMu)
                .OrderBy(hd => hd.SiraNo)
                .Select(hd => hd.DurakId)
                .ToListAsync();

            return View(hat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Hat hat, string orderedDuraklarGidis, string orderedDuraklarDonus)
        {
            if (id != hat.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hat);
                    await _context.SaveChangesAsync();

                    // Hat-Durak İlişkilerini Güncelle
                    var existing = await _context.HatDuraklar.Where(hd => hd.HatId == id).ToListAsync();
                    _context.HatDuraklar.RemoveRange(existing);
                    
                    // GİDİŞ yönünü işle
                    if (!string.IsNullOrEmpty(orderedDuraklarGidis))
                    {
                        var gidisIds = orderedDuraklarGidis.Split(',').Select(int.Parse).ToList();
                        for (int i = 0; i < gidisIds.Count; i++)
                        {
                            _context.HatDuraklar.Add(new HatDurak 
                            { 
                                HatId = id, 
                                DurakId = gidisIds[i],
                                DonusMu = false,
                                SiraNo = i + 1
                            });
                        }
                    }

                    // DÖNÜŞ yönünü işle
                    if (!string.IsNullOrEmpty(orderedDuraklarDonus))
                    {
                        var donusIds = orderedDuraklarDonus.Split(',').Select(int.Parse).ToList();
                        for (int i = 0; i < donusIds.Count; i++)
                        {
                            _context.HatDuraklar.Add(new HatDurak 
                            { 
                                HatId = id, 
                                DurakId = donusIds[i],
                                DonusMu = true,
                                SiraNo = i + 1
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HatExists(hat.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            
            ViewBag.TumDuraklar = await _context.Duraklar.OrderBy(d => d.Ad).ToListAsync();
            // Basitçe boş listeler dönüyoruz hata durumunda
            ViewBag.SeciliDuraklarGidis = new List<int>();
            ViewBag.SeciliDuraklarDonus = new List<int>();

            return View(hat);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var hat = await _context.Hatlar.FindAsync(id);
            if (hat == null) return NotFound();

            _context.Hatlar.Remove(hat);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HatExists(int id)
        {
            return _context.Hatlar.Any(e => e.Id == id);
        }
    }
}
