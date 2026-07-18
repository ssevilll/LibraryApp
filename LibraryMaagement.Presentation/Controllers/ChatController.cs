using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Presentation.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
