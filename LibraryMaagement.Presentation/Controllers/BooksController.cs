using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Presentation.Controllers
{
    public class BooksController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.NavActive = "books";
            return View();
        }
    }
}

