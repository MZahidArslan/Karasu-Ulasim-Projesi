using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using uluşaım_sitesi.Data;
using uluşaım_sitesi.Models;

namespace uluşaım_sitesi.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DuraklarController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DuraklarController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Duraklar.OrderBy(d => d.SiraNo).ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Durak durak)
        {
            if (ModelState.IsValid)
            {
                // Otomatik Sıra No ata
                durak.SiraNo = (_context.Duraklar.Any() ? _context.Duraklar.Max(d => d.SiraNo) : 0) + 1;
                
                _context.Add(durak);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(durak);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var durak = await _context.Duraklar.FindAsync(id);
            if (durak == null) return NotFound();

            return View(durak);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Durak durak)
        {
            if (id != durak.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(durak);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DurakExists(durak.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(durak);
        }

        public async Task<IActionResult> Delete(int? id)
        {
             if (id == null) return NotFound();
             var durak = await _context.Duraklar.FindAsync(id);
             if (durak == null) return NotFound();

             _context.Duraklar.Remove(durak);
             await _context.SaveChangesAsync();
             return RedirectToAction(nameof(Index));
        }

        private bool DurakExists(int id)
        {
            return _context.Duraklar.Any(e => e.Id == id);
        }
    }
}
