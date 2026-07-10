using LibraryMaagement.Presentation.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LibraryMaagement.Presentation.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

    }
}
