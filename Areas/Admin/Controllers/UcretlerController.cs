using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using uluşaım_sitesi.Data;
using uluşaım_sitesi.Models;

namespace uluşaım_sitesi.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UcretlerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UcretlerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Ucretler.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ucret ucret)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ucret);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ucret);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ucret = await _context.Ucretler.FindAsync(id);
            if (ucret == null) return NotFound();

            return View(ucret);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ucret ucret)
        {
            if (id != ucret.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ucret);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UcretExists(ucret.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(ucret);
        }

        public async Task<IActionResult> Delete(int? id)
        {
             if (id == null) return NotFound();
             var ucret = await _context.Ucretler.FindAsync(id);
             if (ucret == null) return NotFound();

             _context.Ucretler.Remove(ucret);
             await _context.SaveChangesAsync();
             return RedirectToAction(nameof(Index));
        }

        private bool UcretExists(int id)
        {
            return _context.Ucretler.Any(e => e.Id == id);
        }
    }
}
