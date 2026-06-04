using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using uluşaım_sitesi.Data;
using uluşaım_sitesi.Models;

namespace uluşaım_sitesi.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SeferSaatleriController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SeferSaatleriController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/SeferSaatleri/Index?hatId=5
        public async Task<IActionResult> Index(int hatId)
        {
            var hat = await _context.Hatlar.FindAsync(hatId);
            if (hat == null) return NotFound();

            ViewBag.Hat = hat;
            
            var saatler = await _context.HatSeferSaatleri
                .Where(s => s.HatId == hatId)
                .OrderBy(s => s.SiraNo)
                .ToListAsync();

            return View(saatler);
        }

        // GET: Admin/SeferSaatleri/Create?hatId=5
        public async Task<IActionResult> Create(int hatId)
        {
            var hat = await _context.Hatlar.FindAsync(hatId);
            if (hat == null) return NotFound();

            ViewBag.Hat = hat;
            return View(new HatSeferSaatleri { HatId = hatId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HatSeferSaatleri seferSaati)
        {
            if (ModelState.IsValid)
            {
                _context.Add(seferSaati);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { hatId = seferSaati.HatId });
            }
            // Hata durumunda Hat bilgisini tekrar yükle
            var hat = await _context.Hatlar.FindAsync(seferSaati.HatId);
            ViewBag.Hat = hat;
            return View(seferSaati);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var seferSaati = await _context.HatSeferSaatleri
                .Include(s => s.Hat)
                .FirstOrDefaultAsync(s => s.Id == id);
                
            if (seferSaati == null) return NotFound();

            ViewBag.Hat = seferSaati.Hat;
            return View(seferSaati);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HatSeferSaatleri seferSaati)
        {
            if (id != seferSaati.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(seferSaati);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SeferSaatiExists(seferSaati.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index), new { hatId = seferSaati.HatId });
            }
            
            // Hata durumunda (Hat navigation null gelebilir, tekrar çekelim veya ViewBag)
             var hat = await _context.Hatlar.FindAsync(seferSaati.HatId);
             ViewBag.Hat = hat;
             
            return View(seferSaati);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var seferSaati = await _context.HatSeferSaatleri
                .Include(s => s.Hat)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (seferSaati == null) return NotFound();

            return View(seferSaati);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var seferSaati = await _context.HatSeferSaatleri.FindAsync(id);
            int hatId = seferSaati.HatId;
            _context.HatSeferSaatleri.Remove(seferSaati);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { hatId = hatId });
        }

        private bool SeferSaatiExists(int id)
        {
            return _context.HatSeferSaatleri.Any(e => e.Id == id);
        }
    }
}
