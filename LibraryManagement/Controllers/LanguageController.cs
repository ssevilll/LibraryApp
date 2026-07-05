using AutoMapper;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class LanguageController(IRepository<Language> repository,
        IMapper mapper) : BaseController
    {
        [HttpGet]
            public async Task<IActionResult> GetLanguages()
            {
                var languages = await repository.GetAllAsync();


                return Ok(new
                {
                    Message = "List of languages",
                    Data = languages
                });
        }
    }
}
