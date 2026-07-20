using LibraryManagement.Presentation.Models;
using LibraryManagement.Presentation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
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
                    return Redirect($"/Account/VerifyEmail?email={Uri.EscapeDataString(model.Email)}");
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
                    return Redirect($"/Account/Login");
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
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var loginDto = new
            {
                email = model.Email,
                password = model.Password
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{ApiBaseUrl}/Account/login",
                loginDto);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>();

            if (result == null || result.Data == null)
            {
                ModelState.AddModelError("", "Login failed.");
                return View(model);
            }

            Response.Cookies.Append(
                "AccessToken",
                result.Data.AccessToken,
                new CookieOptions
                {
                    HttpOnly = false,
                    Secure = false,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });

            Response.Cookies.Append(
                "RefreshToken",
                result.Data.RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddDays(30)
                });



            switch (result.Data.Role.ToUpper())
            {
                case "ADMIN":
                    return Redirect("http://localhost:5136/admin");

                case "LIBRARIAN":
                    return Redirect("http://localhost:5136/librarian");

                case "MEMBER":
                default:
                    return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("AccessToken");
            Response.Cookies.Delete("RefreshToken");

            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }

        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new
            {
                email = model.Email
            };

            var response = await _httpClient.PostAsJsonAsync(
                $"{ApiBaseUrl}/Account/forgotpassword",
                dto);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] =
                    "Password reset link has been sent to your email.";

                return Redirect($"/Account/ForgotPassword");

            }

            ModelState.AddModelError("", "Failed to send reset link.");
            return View(model);
        }

        public IActionResult ResetPassword(string email, string token)
        {
            Console.WriteLine("GET TOKEN:");
            Console.WriteLine(token);


            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = WebUtility.UrlEncode(token)
            };


            return View(model);
        }

        [Authorize]
        public IActionResult UserProfile()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}