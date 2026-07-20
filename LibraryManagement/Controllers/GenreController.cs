using AutoMapper;
using LibraryManagement.Business.DTOs.GenreDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class GenreController(
        IRepository<Genre> repository,
        IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetGenres()
        {
            var genres = await repository.GetAllAsync();

            return Ok(new
            {
                Message = "List of genres",
                Data = mapper.Map<List<GenreReturnDto>>(genres)
            });
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> CreateGenre([FromBody] GenreCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { Message = "Genre name is required." });

            if (await repository.IsExistAsync(x => x.Name == dto.Name))
                return Conflict(new { Message = "Genre already exists." });

            var genre = mapper.Map<Genre>(dto);

            await repository.AddAsync(genre);
            await repository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Genre created successfully",
                Data = mapper.Map<GenreReturnDto>(genre)
            });
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGenre(Guid id, [FromBody] GenreUpdateDto dto)
        {
            var genre = await repository.GetByIdAsync(id);

            if (genre == null)
                return NotFound(new { Message = "Genre not found." });

            if (await repository.IsExistAsync(x =>
                    x.Name == dto.Name &&
                    x.Id != id))
            {
                return Conflict(new
                {
                    Message = "Genre already exists."
                });
            }

            mapper.Map(dto, genre);

            repository.Update(genre);
            await repository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Genre updated successfully",
                Data = mapper.Map<GenreReturnDto>(genre)
            });
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGenre(Guid id)
        {
            var genre = await repository.GetByIdAsync(id);

            if (genre == null)
                return NotFound(new
                {
                    Message = "Genre not found."
                });

            repository.Delete(id);
            await repository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Genre deleted successfully"
            });
        }
    }
}