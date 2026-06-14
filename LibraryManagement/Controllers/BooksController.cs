using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class BooksController(IRepository<Book> repository,
        IRepository<Genre> genreRepository) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var books = await repository.GetAllAsync();
            //todo: auto mapper
            var returndto = books.Select(b => new
            {
                b.Id,
                b.Title,
                b.Description,
                b.PublishedDate,
                b.MainImageUrl,
                b.PageCount,
                b.Rating,
                b.IsNew,
                b.InStock,
                Author = new { b.Author.Id, b.Author.Name },
                Genres = b.Genres.Select(g => new { g.Id, g.Name }),
                AdditionalImages = b.AdditionalImages.Select(i => new { i.Id, i.Url }),
                Library = new { b.Library.Id, b.Library.Name }
            });
            return Ok(new { Message = "List of books", Data = returndto });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(Guid id)
        {
            var book = await repository.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound(new { Message = "Book not found" });
            }
            //todo: auto mapper
            var returndto = new
            {
                book.Id,
                book.Title,
                book.Description,
                book.PublishedDate,
                book.MainImageUrl,
                book.PageCount,
                book.Rating,
                book.IsNew,
                book.InStock,
                Author = new { book.Author.Id, book.Author.Name },
                Genres = book.Genres.Select(g => new { g.Id, g.Name }),
                AdditionalImages = book.AdditionalImages.Select(i => new { i.Id, i.Url }),
                Library = new { book.Library.Id, book.Library.Name }
            };
            return Ok(new { Message = "Book details", Data = returndto });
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
            //todo: auto mapper
            var newBook = new Book
            {
                Title = book.Title,
                Description = book.Description,
                PublishedDate = book.PublishedDate,
                MainImageUrl = book.MainImageUrl,
                PageCount = book.PageCount,
                Rating = book.Rating,
                IsNew = book.IsNew,
                InStock = book.InStock,
                AuthorId = book.AuthorId,
                LibraryId = book.LibraryId
            };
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
