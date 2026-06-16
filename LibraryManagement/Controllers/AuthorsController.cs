using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class AuthorsController(IRepository<Author> authorrepo) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllAuthors()
        {
            var authors = await authorrepo.GetAllAsync();
            return Ok(authors);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorById(Guid id)
        {
            var author = await authorrepo.GetByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            return Ok(author);
        }
        [HttpPost]
        public async Task<IActionResult> CreateAuthor(Author author)
        {
            await authorrepo.AddAsync(author);
            return CreatedAtAction(nameof(GetAuthorById), new { id = author.Id }, author);

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(Guid id, Author author)
        {
            if (id != author.Id)
            {
                return BadRequest();
            }
            var existingAuthor = await authorrepo.GetByIdAsync(id);
            if (existingAuthor == null)
            {
                return NotFound();
            }
            //todo: update service
            //await authorrepo.UpdateAsync(author);
            return NoContent();
        }
        [HttpDelete("{id}")]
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

        //get books by author id
        [HttpGet("{id}/books")]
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
