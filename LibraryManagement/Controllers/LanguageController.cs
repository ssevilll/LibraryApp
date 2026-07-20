using AutoMapper;
using LibraryManagement.Business.DTOs.LanguageDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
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

            var dto = mapper.Map<List<LanguageReturnDto>>(languages);

            return Ok(ResponseModelHelper.CreateSuccessResponse(dto));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> CreateLanguage([FromBody] LanguageCreateDto dto)
        {
            if (dto == null)
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>(
                    "Request body cannot be null."));

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>(
                    "Language name cannot be empty."));

            dto.Name = dto.Name.Trim();

            if (await repository.IsExistAsync(x => x.Name == dto.Name))
                return Conflict(ResponseModelHelper.CreateConflictResponse<string>(
                    "Language already exists."));

            var language = mapper.Map<Language>(dto);

            await repository.AddAsync(language);
            await repository.SaveChangesAsync();

            var result = mapper.Map<LanguageReturnDto>(language);

            return Ok(ResponseModelHelper.CreateSuccessResponse(result));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLanguage(Guid id)
        {
            var language = await repository.GetByIdAsync(id);

            if (language == null)
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>(
                    "Language not found."));

            repository.Delete(id);
            await repository.SaveChangesAsync();

            return Ok(ResponseModelHelper.CreateSuccessResponse(new
            {
                Message = "Language deleted successfully."
            }));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateLanguage(Guid id, [FromBody] LanguageUpdateDto dto)
        {
            if (dto == null)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>(
                    "Request body cannot be null."));
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<string>(
                    "Language name cannot be empty."));
            }

            dto.Name = dto.Name.Trim();

            var language = await repository.GetByIdAsync(id);

            if (language == null)
            {
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<string>(
                    "Language not found."));
            }

            if (await repository.IsExistAsync(x =>
                x.Name == dto.Name &&
                x.Id != id))
            {
                return Conflict(ResponseModelHelper.CreateConflictResponse<string>(
                    "Language already exists."));
            }

            mapper.Map(dto, language);

            repository.Update(language);
            await repository.SaveChangesAsync();

            var result = mapper.Map<LanguageReturnDto>(language);

            return Ok(ResponseModelHelper.CreateSuccessResponse(result));
        }
    }
}
