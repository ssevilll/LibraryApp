using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Presentation.Areas.Librarian.Controllers
{
    [Area("Librarian")]
    [Authorize(Roles = "LIBRARIAN")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Chat()
        {
            return View();
        }
    }
}
