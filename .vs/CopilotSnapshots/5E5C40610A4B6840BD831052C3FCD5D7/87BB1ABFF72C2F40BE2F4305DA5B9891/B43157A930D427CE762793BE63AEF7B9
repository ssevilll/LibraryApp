using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Presentation.ViewModels;
using System.Net.Http.Json;

namespace LibraryManagement.Presentation.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiBaseUrl = "http://localhost:5156/api";

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public IActionResult Register()
        {
            var model = new RegisterViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var registerDto = new
                {
                    model.FullName,
                    model.Email,
                    model.Password,
                    model.Username,
                    model.ConfirmPassword,
                    model.IsSubscriber
                };

                var response = await _httpClient.PostAsJsonAsync(
                    $"{ApiBaseUrl}/Account/register",
                    registerDto);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("VerifyEmail", new { email = model.Email });
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, "Registration failed. Please try again.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                return View(model);
            }
        }

        public IActionResult VerifyEmail(string? email)
        {
            var model = new VerifyEmailViewModel
            {
                Email = email
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var verifyDto = new
                {
                    model.Email,
                    model.Code
                };

                var response = await _httpClient.PostAsJsonAsync(
                    $"{ApiBaseUrl}/Account/verify-email",
                    verifyDto);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Login");
                }

                var errorContent = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, "Email verification failed. Please check your code and try again.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                return View(model);
            }
        }

        public IActionResult Login()
        {
            return View();
        }
    }
}
