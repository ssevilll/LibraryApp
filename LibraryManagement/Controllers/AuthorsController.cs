using AutoMapper;
using LibraryManagement.Business.DTOs.AuthorDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class AuthorsController(IRepository<Author> authorrepo,
        IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllAuthors()
        {
            var authors = await authorrepo.GetAllAsync();
            var authorReturn = mapper.Map<IEnumerable<AuthorReturnDto>>(authors);
            return Ok(authorReturn);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorById(Guid id)
        {
            var author = await authorrepo.GetByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            var authorReturn = mapper.Map<AuthorReturnDto>(author);
            return Ok(authorReturn);
        }
        [HttpPost]
        public async Task<IActionResult> CreateAuthor(AuthorCreateDto author)
        {
            if (author == null)
            {
                return BadRequest();
            }
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var authorEntity = mapper.Map<Author>(author);
            await authorrepo.AddAsync(authorEntity);
            var authorReturn = mapper.Map<AuthorReturnDto>(authorEntity);
            return CreatedAtAction(nameof(GetAuthorById), new { id = authorEntity.Id }, authorReturn);

        }
        [HttpPut("{id}")]
        //todo: authorize 
        public async Task<IActionResult> UpdateAuthor(Guid id, AuthorUpdateDto author)
        {
            if (author == null)
            {
                return BadRequest();
            }
            if (ModelState.IsValid == false) 
            {
                return BadRequest(ModelState);
            }
            var existingAuthor = await authorrepo.GetByIdAsync(id);
            if (existingAuthor == null)
            {
                return NotFound();
            }
            //todo: update service
            //await authorrepo.UpdateAsync(author);
            if (await authorrepo.IsExistAsync(a => a.Name == author.Name && a.Id != id))
            {
                return Conflict("Author with the same name already exists.");
            }
            existingAuthor.Name = author.Name;
            await authorrepo.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        //todo: authorize
        public async Task<IActionResult> DeleteAuthor(Guid id)
        {
            var existingAuthor = await authorrepo.GetByIdAsync(id);
            if (existingAuthor == null)
            {
                return NotFound();
            }
            authorrepo.Delete(id);
            return NoContent();
        }

        [HttpGet("{id}/books")]
        //todo: for front convert id to name and get books by author name
        public async Task<IActionResult> GetBooksByAuthorId(Guid id)
        {
            var author = await authorrepo.GetByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            var books = author.Books;
            return Ok(books);
        }
    }
}
