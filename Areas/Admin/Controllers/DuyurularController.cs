using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using uluşaım_sitesi.Data;
using uluşaım_sitesi.Models;

namespace uluşaım_sitesi.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DuyurularController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DuyurularController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Duyurular.OrderByDescending(d => d.Tarih).ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Duyuru duyuru)
        {
            if (ModelState.IsValid)
            {
                _context.Add(duyuru);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(duyuru);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var duyuru = await _context.Duyurular.FindAsync(id);
            if (duyuru == null) return NotFound();

            return View(duyuru);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Duyuru duyuru)
        {
            if (id != duyuru.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(duyuru);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DuyuruExists(duyuru.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(duyuru);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var duyuru = await _context.Duyurular.FindAsync(id);
            if (duyuru == null) return NotFound();

            _context.Duyurular.Remove(duyuru);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DuyuruExists(int id)
        {
            return _context.Duyurular.Any(e => e.Id == id);
        }
    }
}
