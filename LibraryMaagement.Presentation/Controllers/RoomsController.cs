using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LibraryManagement.Business.DTOs.LibraryDTOs;
using LibraryManagement.Business.DTOs.ReservationDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Presentation.Controllers;

public class RoomsController : Controller
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _configuration;

    public RoomsController(IHttpClientFactory factory, IConfiguration configuration)
    {
        _factory = factory;
        _configuration = configuration;
    }

    private HttpClient CreateClient()
    {
        var client = _factory.CreateClient();
        client.BaseAddress = new Uri(_configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5156/");
        var token = Request.Cookies["AccessToken"];
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetRooms()
    {
        var response = await CreateClient().GetAsync("api/Room");
        return Content(await response.Content.ReadAsStringAsync(), "application/json");
    }

    [HttpGet]
    public async Task<IActionResult> GetLibraries()
    {
        var response = await CreateClient().GetAsync("api/Library");
        return Content(await response.Content.ReadAsStringAsync(), "application/json");
    }

    [HttpGet]
    public async Task<IActionResult> GetAvailableHours(Guid roomId, DateOnly date)
    {
        var response = await CreateClient().GetAsync($"api/Room/{roomId}/available-hours?date={date:yyyy-MM-dd}");
        return Content(await response.Content.ReadAsStringAsync(), "application/json");
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Reserve()
    {
        using var reader = new StreamReader(Request.Body);
        var body = await reader.ReadToEndAsync();

        var dto = JsonSerializer.Deserialize<ReservationCreateDto>(
            body,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (dto == null)
            return BadRequest("DTO is null");

        var json = JsonSerializer.Serialize(dto);
        Console.WriteLine(json);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await CreateClient().PostAsync("api/Reservation", content);

        return StatusCode((int)response.StatusCode,
            await response.Content.ReadAsStringAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Filter(Guid? libraryId, int? minCapacity, List<Guid>? amenityIds, DateTime? date, bool? availableOnly)
    {
        var url = new StringBuilder("api/Room/filter?");

        if (libraryId.HasValue)
            url.Append($"LibraryId={libraryId}&");

        if (minCapacity.HasValue)
            url.Append($"MinCapacity={minCapacity}&");

        if (date.HasValue)
            url.Append($"Date={date:yyyy-MM-dd}&");

        if (availableOnly == true)
            url.Append("AvailableOnly=true&");

        if (amenityIds != null)
        {
            foreach (var id in amenityIds)
                url.Append($"AmenityIds={id}&");
        }

        var response = await CreateClient().GetAsync(url.ToString());

        return Content(await response.Content.ReadAsStringAsync(), "application/json");
    }

    [HttpGet]
    public async Task<IActionResult> GetAmenities()
    {
        var response = await CreateClient().GetAsync("api/Amenity");

        return Content(
            await response.Content.ReadAsStringAsync(),
            "application/json");
    }
}
