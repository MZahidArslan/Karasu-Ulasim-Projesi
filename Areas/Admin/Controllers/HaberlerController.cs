using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using uluşaım_sitesi.Data;
using uluşaım_sitesi.Models;

namespace uluşaım_sitesi.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HaberlerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public HaberlerController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Haberler.OrderByDescending(h => h.Tarih).ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Haber haber, IFormFile? resimDosyasi)
        {
            if (ModelState.IsValid)
            {
                if (resimDosyasi != null)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    string fileName = Path.GetFileNameWithoutExtension(resimDosyasi.FileName);
                    string extension = Path.GetExtension(resimDosyasi.FileName);
                    fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                    string path = Path.Combine(wwwRootPath + "/img/", fileName);
                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await resimDosyasi.CopyToAsync(fileStream);
                    }
                    haber.ResimYolu = "/img/" + fileName;
                }
                
                _context.Add(haber);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(haber);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var haber = await _context.Haberler.FindAsync(id);
            if (haber == null) return NotFound();

            return View(haber);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Haber haber, IFormFile? resimDosyasi)
        {
            if (id != haber.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (resimDosyasi != null)
                    {
                         // Delete old image if needed, or just upload new one
                        string wwwRootPath = _hostEnvironment.WebRootPath;
                        string fileName = Path.GetFileNameWithoutExtension(resimDosyasi.FileName);
                        string extension = Path.GetExtension(resimDosyasi.FileName);
                        fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                        string path = Path.Combine(wwwRootPath + "/img/", fileName);
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await resimDosyasi.CopyToAsync(fileStream);
                        }
                        haber.ResimYolu = "/img/" + fileName;
                    }

                    _context.Update(haber);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HaberExists(haber.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(haber);
        }

        public async Task<IActionResult> Delete(int? id)
        {
             if (id == null) return NotFound();
             var haber = await _context.Haberler.FindAsync(id);
             if (haber == null) return NotFound();

             _context.Haberler.Remove(haber);
             await _context.SaveChangesAsync();
             return RedirectToAction(nameof(Index));
        }

        private bool HaberExists(int id)
        {
            return _context.Haberler.Any(e => e.Id == id);
        }
    }
}
