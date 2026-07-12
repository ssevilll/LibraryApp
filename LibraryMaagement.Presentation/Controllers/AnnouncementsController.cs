using System.Text.Json;
using LibraryManagement.Presentation.Models;
using LibraryManagement.Presentation.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Presentation.Controllers
{
    public class AnnouncementsController : Controller
    {
        private readonly HttpClient _httpClient;

        public AnnouncementsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5156/");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/Announcement");

            if (!response.IsSuccessStatusCode)
                return View(new List<AnnouncementViewModel>());

            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = JsonSerializer.Deserialize<ApiResponse<List<AnnouncementViewModel>>>(json, options);

            return View(result?.Data ?? new List<AnnouncementViewModel>());
        }
    }
}