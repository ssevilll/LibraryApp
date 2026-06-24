using AutoMapper;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class BooksController(IRepository<Book> repository,
        IRepository<Genre> genreRepository,
        IMapper mapper) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var books = await repository.GetAllAsync();
            
            var bookReturnDtos = mapper.Map<IEnumerable<BookReturnDto>>(books);
            return Ok(new { Message = "List of books", Data = bookReturnDtos });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(Guid id)
        {
            var book = await repository.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound(new { Message = "Book not found" });
            }
            
            var bookReturn = mapper.Map<BookReturnDto>(book);
            return Ok(new { Message = "Book details", Data = bookReturn });
        }

        //todo: authorize
        [HttpPost]
        public async Task<IActionResult> CreateBook([FromBody] BookCreateDto book)
        {
            if (book == null)
            {
                return BadRequest(new { Message = "Invalid book data" });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(new { Message = "Invalid book data", Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }

            var newBook = mapper.Map<Book>(book);
            newBook.Genres = new List<Genre>();
            if (book.GenreIds != null && book.GenreIds.Any())
            {
                foreach (var genreId in book.GenreIds)
                {
                    var genre = await genreRepository.GetByIdAsync(genreId);
                    if (genre != null)
                    {
                        newBook.Genres.Add(genre);
                    }
                }
            }
            newBook.AdditionalImages = new List<Image>();
            if (book.AdditionalImageUrls != null && book.AdditionalImageUrls.Any())
            {
                foreach (var imageUrl in book.AdditionalImageUrls)
                {
                    newBook.AdditionalImages.Add(new Image { Url = imageUrl });
                }
            }
            newBook.CreatedAt = DateTime.UtcNow;
            await repository.AddAsync(newBook);
            await repository.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, new { Message = "Book created successfully", Data = newBook });
        }

        //todo: authorize
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(Guid id, [FromBody] Book book)
        {
            if (book == null || id != book.Id)
            {
                return BadRequest(new { Message = "Invalid book data" });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(new { Message = "Invalid book data", Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }
            var existingBook = await repository.GetByIdAsync(id);
            if (existingBook == null)
            {
                return NotFound(new { Message = "Book not found" });
            }
            if (await repository.IsExistAsync(b => b.Title == book.Title && b.AuthorId == book.AuthorId && b.Id != id))
            {
                return Conflict(new { Message = "A book with the same title and author already exists" });
            }
            book.UpdatedAt = DateTime.UtcNow;
            repository.Update(book);
            await repository.SaveChangesAsync();
            return Ok(new { Message = "Book updated successfully", Data = book });
        }

        //todo: authorize
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(Guid id)
        {
            var existingBook = await repository.GetByIdAsync(id);
            if (existingBook == null)
            {
                return NotFound(new { Message = "Book not found" });
            }
            repository.Delete(id);
            await repository.SaveChangesAsync();
            return Ok(new { Message = "Book deleted successfully" });
        }

    }
}
