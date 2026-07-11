using LibraryManagement.Business.DTOs.BookDTOs;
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

            // Get selected book
            var response = await client.GetAsync($"http://localhost:5156/api/Books/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<BookDetailsViewModel>>();

            if (result == null || result.Data == null)
                return NotFound();

            var book = result.Data;

            // Get recommended books (same genre)
            if (book.Genres.Any())
            {
                var filter = new BookFilterDto
                {
                    GenreNames = new List<string>
            {
                book.Genres.First()
            }
                };

                var filterResponse = await client.PostAsJsonAsync(
                    "http://localhost:5156/api/Books/filter",
                    filter);

                if (filterResponse.IsSuccessStatusCode)
                {
                    var recommended =
                        await filterResponse.Content.ReadFromJsonAsync<ApiResponse<IEnumerable<BookDetailsViewModel>>>();

                    return View(new BookDetailsPageViewModel
                    {
                        Book = book,
                        RecommendedBooks = recommended?.Data?
                            .Where(x => x.Id != book.Id)
                            .Take(6)
                            .ToList() ?? new()
                    });
                }
                else
                {
                    ViewBag.Recommended = new List<BookDetailsViewModel>();
                }
            }
            else
            {
                ViewBag.Recommended = new List<BookDetailsViewModel>();
            }

            return View(book);
        }
    }
}

