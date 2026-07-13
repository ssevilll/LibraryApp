using LibraryManagement.Business.DTOs.AuthorDTOs;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace LibraryManagement.Presentation.Areas.Admin.Controllers;

[Area("Admin")]
[Route("[controller]/[action]")]
public class AdminApiController : Controller
{
    private readonly HttpClient _httpClient;
    private const string ApiBaseUrl = "http://localhost:5156/api";

    public AdminApiController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient();
    }

    private void AddToken()
    {
        var token = Request.Cookies["AccessToken"];

        Console.WriteLine("TOKEN:");
        Console.WriteLine(token ?? "NULL");

        if (!string.IsNullOrWhiteSpace(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAuthors()
    {
        AddToken();

        var response = await _httpClient.GetAsync($"{ApiBaseUrl}/Authors");

        var json = await response.Content.ReadAsStringAsync();

        return Content(json, "application/json");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAuthor([FromBody] AuthorCreateDto dto)
    {
        AddToken();

        var response = await _httpClient.PostAsJsonAsync(
            $"{ApiBaseUrl}/Authors",
            dto);

        var json = await response.Content.ReadAsStringAsync();

        return Content(json, "application/json");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAuthor(Guid id, [FromBody] AuthorUpdateDto dto)
    {
        AddToken();

        var response = await _httpClient.PutAsJsonAsync(
            $"{ApiBaseUrl}/Authors/{id}", dto);

        var json = await response.Content.ReadAsStringAsync();

        Console.WriteLine("STATUS: " + response.StatusCode);
        Console.WriteLine("BODY:");
        Console.WriteLine(json);

        return Content(json, "application/json");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(Guid id)
    {
        AddToken();

        var response = await _httpClient.DeleteAsync(
            $"{ApiBaseUrl}/Authors/{id}");

        var json = await response.Content.ReadAsStringAsync();

        return Content(json, "application/json");
    }
}