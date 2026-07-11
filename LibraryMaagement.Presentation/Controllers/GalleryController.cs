using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Presentation.Controllers
{
    public class GalleryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
