using LibraryManagement.Presentation.ViewModels;
using LibraryManagement.Presentation.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace LibraryManagement.Presentation.Controllers;
public class HomeController : Controller
{
    private readonly HttpClient _client;


    public HomeController(IHttpClientFactory factory)
    {
        _client = factory.CreateClient();
    }


    public async Task<IActionResult> Index()
    {

        var response =
            await _client.GetFromJsonAsync<ApiResponse<List<ApiBookModel>>>(
                "http://localhost:5156/api/Books");


        var libraries =
            await _client.GetFromJsonAsync<List<ApiLibraryModel>>(
                "http://localhost:5156/api/Library");


        


        var books = response?.Data ?? new List<ApiBookModel>();

        string? favoriteGenre = null;
        List<BookViewModel> recommendedBooks = new();

        if (Request.Cookies.ContainsKey("AccessToken"))
        {
            try
            {
                var stats =
                    await _client.GetFromJsonAsync<UserStatisticsResponse>(
                        "http://localhost:5156/api/UserStatistics");

                if (stats?.Success == true &&
                    stats.Data.GenreStatistics.Any())
                {
                    favoriteGenre = stats.Data.GenreStatistics
                        .OrderByDescending(x => x.Count)
                        .First()
                        .Genre;

                    recommendedBooks = books
                        .Where(b => b.Genres != null &&
                                    b.Genres.Any(g => g == favoriteGenre))
                        .Take(8)
                        .Select(x => new BookViewModel
                        {
                            Id = x.Id,
                            Title = x.Title,
                            Description = x.Description,
                            PublishedDate = x.PublishedDate,
                            MainImageUrl = x.MainImageUrl,
                            PageCount = x.PageCount,
                            Rating = x.Rating,
                            IsNew = x.IsNew,
                            InStock = x.InStock
                        })
                        .ToList();
                }
            }
            catch
            {
                var errorMessage = "Failed to fetch user statistics.";
            }
        }



        var model = new HomeViewModel
        {
            MostWanted = books
            .OrderBy(x=>x.PublishedDate)
                .Where(x=>x.InStock)
                .Take(8)
                .Select(x => new BookViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    PublishedDate = x.PublishedDate,
                    MainImageUrl = x.MainImageUrl,
                    PageCount = x.PageCount,
                    Rating = x.Rating,
                    IsNew = x.IsNew,
                    InStock = x.InStock
                })
                .ToList(),


            Highlighted = books
                .OrderByDescending(x => x.Rating)
                .Take(8)
                .Select(x => new BookViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    PublishedDate = x.PublishedDate,
                    MainImageUrl = x.MainImageUrl,
                    PageCount = x.PageCount,
                    Rating = x.Rating,
                    IsNew = x.IsNew,
                    InStock = x.InStock
                })
                .ToList(),



            Libraries = libraries.Select(lib => new LibraryViewModel
            {
                Name = lib.Name,
                Location = lib.Location,
                PhoneNumber = lib.PhoneNumber,
                Email = lib.Email,

                }).ToList(),

            Recommended = recommendedBooks,
            FavoriteGenre = favoriteGenre,

        };
        return View(model);
    }
}