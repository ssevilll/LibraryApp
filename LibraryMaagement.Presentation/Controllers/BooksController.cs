using LibraryManagement.Presentation.Models;
using LibraryManagement.Presentation.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Presentation.Controllers
{
    public class BooksController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BooksController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            ViewBag.NavActive = "books";
            return View();
        }

        public async Task<IActionResult> Details(Guid id)
        {
            ViewBag.NavActive = "books";

            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync($"http://localhost:5156/api/Books/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<BookDetailsViewModel>>();

            if (result == null || result.Data == null)
                return NotFound();

            return View(result.Data);
        }
    }
}

