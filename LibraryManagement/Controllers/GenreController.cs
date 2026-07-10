using LibraryManagement.DataAccess.Concretes;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class GenreController(
        IRepository<Genre> repository
        ) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetGenres()
        {
            var genres = await repository.GetAllAsync();


            return Ok(new
            {
                Message = "List of genres",
                Data = genres
            });
        }
    }
}
