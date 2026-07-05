using AutoMapper;
using LibraryManagement.Business.DTOs.AuthorDTOs;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using LibraryManagement.DataAccess.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    public class AuthorsController(
        IRepository<Author> authorrepo,
        IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllAuthors()
        {
            var authors = await authorrepo.GetAllAsync(
                q => q
                    .Include(a => a.Books)
                        .ThenInclude(b => b.Genres)
                    .Include(a => a.Books)
                        .ThenInclude(b => b.AdditionalImages)
                    .Include(a => a.Books)
                        .ThenInclude(b => b.BookLanguages)
                        .ThenInclude(bl => bl.Language));

            var authorReturn = mapper.Map<IEnumerable<AuthorReturnDto>>(authors);

            return Ok(ResponseModelHelper.CreateSuccessResponse(authorReturn));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorById(Guid id)
        {
            var author = await authorrepo.GetByFilterAsync(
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
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<AuthorReturnDto>(
                    "Author not found."));
            }

            var authorReturn = mapper.Map<AuthorReturnDto>(author);

            return Ok(ResponseModelHelper.CreateSuccessResponse(authorReturn));
        }

        [HttpPost]
        //todo: authorize
        public async Task<IActionResult> CreateAuthor(AuthorCreateDto author)
        {
            if (author == null)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<AuthorReturnDto>(
                    "Request body cannot be null."));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<AuthorReturnDto>(
                    ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList()));
            }

            if (await authorrepo.IsExistAsync(a => a.Name == author.Name))
            {
                return Conflict(ResponseModelHelper.CreateConflictResponse<AuthorReturnDto>(
                    "Author with the same name already exists."));
            }

            var authorEntity = mapper.Map<Author>(author);

            await authorrepo.AddAsync(authorEntity);
            await authorrepo.SaveChangesAsync();

            var authorReturn = mapper.Map<AuthorReturnDto>(authorEntity);

            return CreatedAtAction(
                nameof(GetAuthorById),
                new { id = authorEntity.Id },
                ResponseModelHelper.CreateSuccessResponse(authorReturn));
        }

        [HttpPut("{id}")]
        //todo: authorize
        public async Task<IActionResult> UpdateAuthor(Guid id, AuthorUpdateDto author)
        {
            if (author == null)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<object>(
                    "Request body cannot be null."));
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ResponseModelHelper.CreateBadRequestResponse<object>(
                    ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList()));
            }

            var existingAuthor = await authorrepo.GetByIdAsync(id);

            if (existingAuthor == null)
            {
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<object>(
                    "Author not found."));
            }

            if (await authorrepo.IsExistAsync(a => a.Name == author.Name && a.Id != id))
            {
                return Conflict(ResponseModelHelper.CreateConflictResponse<object>(
                    "Author with the same name already exists."));
            }

            existingAuthor.Name = author.Name;

            await authorrepo.SaveChangesAsync();

            return Ok(ResponseModelHelper.CreateSuccessResponse<object>(null));
        }

        [HttpDelete("{id}")]
        //todo: authorize
        public async Task<IActionResult> DeleteAuthor(Guid id)
        {
            var existingAuthor = await authorrepo.GetByIdAsync(id);

            if (existingAuthor == null)
            {
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<object>(
                    "Author not found."));
            }

            authorrepo.Delete(id);
            await authorrepo.SaveChangesAsync();

            return Ok(ResponseModelHelper.CreateSuccessResponse<object>(null));
        }

        [HttpGet("{id}/books")]
        public async Task<IActionResult> GetBooksByAuthorId(Guid id)
        {
            var author = await authorrepo.GetByFilterAsync(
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
                return NotFound(ResponseModelHelper.CreateNotFoundResponse<object>(
                    "Author not found."));
            }

            var books = mapper.Map<List<BookReturnDto>>(author.Books);

            return Ok(ResponseModelHelper.CreateSuccessResponse(books));
        }
    }
}