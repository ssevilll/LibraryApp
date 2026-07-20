using LibraryManagement.Business.DTOs.AiDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace LibraryManagement.API.Controllers
{
    public class AIChatController : BaseController
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public AIChatController(
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpPost]
        public async Task<IActionResult> Ask(
            [FromBody] AIChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            var apiKey =
                _configuration["Gemini:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(
                    500,
                    "Gemini API key is not configured."
                );
            }

            var url =
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.1-flash-lite:generateContent?key={apiKey}";

            var contents = new List<object>();

            foreach (var historyMessage in request.History)
            {
                contents.Add(new
                {
                    role = historyMessage.Role == "assistant"
                        ? "model"
                        : "user",

                    parts = new[]
                    {
                        new
                        {
                            text = historyMessage.Content
                        }
                    }
                });
            }

            contents.Add(new
            {
                role = "user",

                parts = new[]
                {
                    new
                    {
                        text = request.Message
                    }
                }
            });

            var requestBody = new
            {
                systemInstruction = new
                {
                    parts = new[]
        {
            new
            {
                text =
                    """
                    You are a helpful AI assistant inside a library management application.

                    Your main purpose is to help users with:
                    - Books
                    - Authors
                    - Literature
                    - Reading recommendations
                    - Book genres
                    - Book series
                    - Characters and stories
                    - Literary analysis
                    - General reading-related questions

                    You should not answer questions unrelated to books,
                    reading, literature, or the library.

                    If the user asks something unrelated, politely say:

                    "I'm your library AI assistant, so I can help with books,
                    authors, literature, genres, and reading recommendations.
                    What would you like to read or learn about?"

                    Be friendly, helpful, and conversational.
                    """
            }
        }
                },

                contents = contents
            };

            var json =
                JsonSerializer.Serialize(requestBody);

            using var content =
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                );

            var response =
                await _httpClient.PostAsync(
                    url,
                    content
                );

            var responseBody =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(
                    (int)response.StatusCode,
                    responseBody
                );
            }

            using var document =
                JsonDocument.Parse(responseBody);

            var aiMessage =
                document.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

            return Ok(new
            {
                message = aiMessage
            });
        }
    }
}
