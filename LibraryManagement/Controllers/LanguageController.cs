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

        [HttpPost]
        public async Task<IActionResult> CreateLanguage(string languageName)
        {
            if (string.IsNullOrWhiteSpace(languageName))
            {
                return BadRequest(new
                {
                    Message = "Language name is null or empty"
                });
            }

            languageName = languageName.Trim();

            if (await repository.IsExistAsync(x => x.Name == languageName))
            {
                return Conflict(new
                {
                    Message = "Language already exists"
                });
            }

            var language = new Language
            {
                Name = languageName
            };

            await repository.AddAsync(language);
            await repository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Language created successfully",
                Data = language
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLanguageById(Guid id)
        {
            var language = await repository.GetByIdAsync(id);
            if (language == null)
            {
                return NotFound(new
                {
                    Message = "Language not found"
                });
            }
            return Ok(new
            {
                Message = "Language found",
                Data = language
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLanguage(Guid id)
        {
            var language = await repository.GetByIdAsync(id);
            if (language == null)
            {
                return NotFound(new
                {
                    Message = "Language not found"
                });
            }
            repository.Delete(id);
            await repository.SaveChangesAsync();
            return Ok(new
            {
                Message = "Language deleted successfully"
            });
        }
    }
}
