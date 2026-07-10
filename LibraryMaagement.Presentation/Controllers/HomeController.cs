using LibraryMaagement.Presentation.Models;
using LibraryManagement.Presentation.ViewModels;
using LibraryManagement.Presentation.Models;
using LibraryManagement.Presentation.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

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



        var model = new HomeViewModel
        {
            MostWanted = books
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

                }).ToList()
                
        };
        return View(model);
    }
}