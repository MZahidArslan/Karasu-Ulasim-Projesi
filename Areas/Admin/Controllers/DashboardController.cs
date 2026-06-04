using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace uluşaım_sitesi.Areas.Admin.Controllers
{
    [Area("Admin")]
    // [Authorize] // Will enable this after Identity setup is complete and user is seeded
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
