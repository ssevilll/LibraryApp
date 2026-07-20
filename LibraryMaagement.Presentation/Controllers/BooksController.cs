using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.DTOs.CommentDTOs;
using LibraryManagement.Business.DTOs.ShelfDTOs;
using LibraryManagement.DataAccess.Models.Response;
using LibraryManagement.Presentation.Models;
using LibraryManagement.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace LibraryManagement.Presentation.Controllers
{
    public class BooksController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BooksController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        private HttpClient CreateClient()
        {
            var client = _httpClientFactory.CreateClient();

            var token = Request.Cookies["AccessToken"];

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            return client;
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

                    if (recommended == null || recommended.Data == null)
                    {
                        ViewBag.Recommended = new List<BookDetailsViewModel>();
                    }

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

            return View(new BookDetailsPageViewModel
            {
                Book = book,
                RecommendedBooks = new List<BookDetailsViewModel>()
            });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddComment(CommentCreateDto dto)
        {
            var client = CreateClient();

            var response = await client.PostAsJsonAsync(
                "http://localhost:5156/api/Comment",
                dto);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Review submitted successfully!";
            }
            else
            {
                var message = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(message))
                    message = "Couldn't submit your review.";

                TempData["Error"] = message;
            }

            return RedirectToAction(nameof(Details), new { id = dto.BookId });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> BorrowBook(Guid bookId)
        {
            var client = CreateClient();

            var response = await client.PostAsync(
                $"http://localhost:5156/api/Books/{bookId}/borrow",
                null);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Borrow request submitted successfully.";
            }
            else
            {
                var errorResponse =
            await response.Content.ReadFromJsonAsync<ResponseModel<object>>();

                TempData["Error"] =
                    errorResponse?.Errors?.FirstOrDefault()
                    ?? "Unable to borrow this book.";
            }

            return RedirectToAction(nameof(Details), new { id = bookId });
        }


        [HttpGet]
        public async Task<IActionResult> GetShelves()
        {
            var client = CreateClient();

            var response = await client.GetAsync("http://localhost:5156/api/Shelf");

            if (!response.IsSuccessStatusCode)
                return Unauthorized();

            var json = await response.Content.ReadAsStringAsync();

            return Content(json, "application/json");
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddBookToShelf([FromBody] AddBookToShelfModel request)
        {
            var client = CreateClient();

            var response = await client.PostAsJsonAsync(
                $"http://localhost:5156/api/Shelf/{request.ShelfId}/books",
                new
                {
                    BookId = request.BookId
                });

            if (response.IsSuccessStatusCode)
                return Ok();

            return BadRequest(await response.Content.ReadAsStringAsync());
        }


    }
}

