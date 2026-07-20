using AutoMapper;
using LibraryManagement.Business.DTOs.AuthorDTOs;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    public class AuthorsController(
        IRepository<Author> authorRepository,
        IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllAuthors()
        {
            var authors = await authorRepository.GetAllAsync(
                q => q
                    .Include(a => a.Books)
                        .ThenInclude(b => b.Genres)
                    .Include(a => a.Books)
                        .ThenInclude(b => b.AdditionalImages)
                    .Include(a => a.Books)
                        .ThenInclude(b => b.BookLanguages)
                        .ThenInclude(bl => bl.Language)
                    .Include(a => a.Books)
                        .ThenInclude(b => b.Comments)
                        .ThenInclude(c => c.AppUser));

            var authorDtos = mapper.Map<List<AuthorReturnDto>>(authors);

            return Ok(ResponseModelHelper.CreateSuccessResponse(authorDtos));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorById(Guid id)
        {
            var author = await authorRepository.GetByFilterAsync(
                a => a.Id == id,
                q => q
                    .Include(a => a.Books)
                        .ThenInclude(b => b.Genres)
                    .Include(a => a.Books)
                        .ThenInclude(b => b.AdditionalImages)
                    .Include(a => a.Books)
                        .ThenInclude(b => b.BookLanguages)
                        .ThenInclude(bl => bl.Language)
                    .Include(a => a.Books)
                        .ThenInclude(b => b.Comments)
                        .ThenInclude(c => c.AppUser));

            if (author == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "Author not found."));
            }

            var dto = mapper.Map<AuthorReturnDto>(author);

            return Ok(ResponseModelHelper.CreateSuccessResponse(dto));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> CreateAuthor([FromBody] AuthorCreateDto createDto)
        {
            if (createDto == null)
            {
                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>(
                        "Request body cannot be null."));
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>(errors));
            }

            if (await authorRepository.IsExistAsync(a => a.Name == createDto.Name))
            {
                return Conflict(
                    ResponseModelHelper.CreateConflictResponse<string>(
                        "Author with this name already exists."));
            }

            var author = mapper.Map<Author>(createDto);

            await authorRepository.AddAsync(author);
            await authorRepository.SaveChangesAsync();

            var dto = mapper.Map<AuthorReturnDto>(author);

            return CreatedAtAction(
                nameof(GetAuthorById),
                new { id = author.Id },
                ResponseModelHelper.CreateSuccessResponse(dto));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(
            Guid id,
            [FromBody] AuthorUpdateDto updateDto)
        {
            if (updateDto == null)
            {
                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>(
                        "Request body cannot be null."));
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>(errors));
            }

            var author = await authorRepository.GetByIdAsync(id);

            if (author == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "Author not found."));
            }

            if (await authorRepository.IsExistAsync(a =>
                    a.Name == updateDto.Name &&
                    a.Id != id))
            {
                return Conflict(
                    ResponseModelHelper.CreateConflictResponse<string>(
                        "Author with this name already exists."));
            }

            mapper.Map(updateDto, author);

            authorRepository.Update(author);
            await authorRepository.SaveChangesAsync();

            var dto = mapper.Map<AuthorReturnDto>(author);

            return Ok(ResponseModelHelper.CreateSuccessResponse(dto));
        }


        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(Guid id)
        {
            var author = await authorRepository.GetByIdAsync(id);

            if (author == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "Author not found."));
            }

            authorRepository.Delete(id);
            await authorRepository.SaveChangesAsync();

            return Ok(ResponseModelHelper.CreateSuccessResponse(new
            {
                Message = "Author deleted successfully."
            }));
        }

        [HttpGet("{id}/books")]
        public async Task<IActionResult> GetBooksByAuthorId(Guid id)
        {
            var author = await authorRepository.GetByFilterAsync(
                a => a.Id == id,
                q => q
                    .Include(a => a.Books)
                        .ThenInclude(b => b.Genres)
                    .Include(a => a.Books)
                        .ThenInclude(b => b.AdditionalImages)
                    .Include(a => a.Books)
                        .ThenInclude(b => b.BookLanguages)
                        .ThenInclude(bl => bl.Language));

            if (author == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "Author not found."));
            }

            var books = mapper.Map<List<BookReturnDto>>(author.Books);

            return Ok(ResponseModelHelper.CreateSuccessResponse(books));
        }
    }
}