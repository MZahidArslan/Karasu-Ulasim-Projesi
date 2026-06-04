using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using uluşaım_sitesi.Data;
using uluşaım_sitesi.Models;

namespace uluşaım_sitesi.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SlidersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public SlidersController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Sliders.OrderBy(s => s.SiraNo).ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Slider slider, IFormFile? resimDosyasi)
        {
            if (resimDosyasi != null)
            {
                // ResimYolu is populated after upload, so exclude it from validation
                ModelState.Remove("ResimYolu");
            }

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
                    slider.ResimYolu = "/img/" + fileName;
                }

                _context.Add(slider);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(slider);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null) return NotFound();

            return View(slider);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Slider slider, IFormFile? resimDosyasi)
        {
            if (id != slider.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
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
                        slider.ResimYolu = "/img/" + fileName;
                    }
                    _context.Update(slider);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SliderExists(slider.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(slider);
        }

        public async Task<IActionResult> Delete(int? id)
        {
             if (id == null) return NotFound();
             var slider = await _context.Sliders.FindAsync(id);
             if (slider == null) return NotFound();

             _context.Sliders.Remove(slider);
             await _context.SaveChangesAsync();
             return RedirectToAction(nameof(Index));
        }

        private bool SliderExists(int id)
        {
            return _context.Sliders.Any(e => e.Id == id);
        }
    }
}
