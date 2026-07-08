using AutoMapper;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraryManagement.API.Controllers
{
    public class BooksController(IRepository<Book> repository,
        IRepository<Genre> genreRepository,
        IRepository<Language> languageRepository,
        IRepository<AppUser> userRepository,
        IMapper mapper,
        BorrowingService borrowingService,
        IFileService fileService) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var books = await repository.GetAllAsync(
                q => q
                    .Include(b => b.BookLanguages)
                    .ThenInclude(bl => bl.Language)
                    .Include(b => b.Genres)
                    .Include(b => b.AdditionalImages));

            var result = mapper.Map<IEnumerable<BookReturnDto>>(books);

            return Ok(new
            {
                Message = "List of books",
                Data = result
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(Guid id)
        {
            var book = await repository.GetByFilterAsync(
                b => b.Id == id,
                q => q
                    .Include(b => b.BookLanguages)
                    .ThenInclude(bl => bl.Language)
                    .Include(b => b.Genres)
                    .Include(b => b.AdditionalImages));

            if (book == null)
            {
                return NotFound(new { Message = "Book not found" });
            }

            var result = mapper.Map<BookReturnDto>(book);

            return Ok(new
            {
                Message = "Book details",
                Data = result
            });
        }

        //todo: authorize
        [HttpPost]
        public async Task<IActionResult> CreateBook([FromForm] BookCreateDto book)
        {
            if (book == null)
            {
                return BadRequest(new { Message = "Invalid book data" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Message = "Invalid book data",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                });
            }

            var newBook = mapper.Map<Book>(book);

            // Genres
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

            // Languages
            newBook.BookLanguages = new List<BookLanguage>();

            if (book.LanguageIds != null && book.LanguageIds.Any())
            {
                foreach (var languageId in book.LanguageIds)
                {
                    var language = await languageRepository.GetByIdAsync(languageId);

                    if (language != null)
                    {
                        newBook.BookLanguages.Add(new BookLanguage
                        {
                            LanguageId = languageId,
                            Language = language
                        });
                    }
                }
            }

            // Main image
            if (book.MainImage != null)
            {
                newBook.MainImageUrl = await fileService.SaveFileAsync(book.MainImage, "books");
            }

            // Additional Images
            newBook.AdditionalImages = new List<Image>();

            if (book.AdditionalImages != null && book.AdditionalImages.Any())
            {
                foreach (var image in book.AdditionalImages)
                {
                    var imagePath = await fileService.SaveFileAsync(image, "books");

                    newBook.AdditionalImages.Add(new Image
                    {
                        Url = imagePath
                    });
                }
            }

            newBook.CreatedAt = DateTime.UtcNow;

            await repository.AddAsync(newBook);
            await repository.SaveChangesAsync();

            var response = mapper.Map<BookReturnDto>(newBook);

            return CreatedAtAction(
                nameof(GetBookById),
                new { id = newBook.Id },
                new
                {
                    Message = "Book created successfully",
                    Data = response
                });
        }

        //todo: authorize
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(Guid id, [FromForm] BookUpdateDto book)
        {
            if (book == null)
            {
                return BadRequest(new { Message = "Invalid book data" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Message = "Invalid book data",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                });
            }

            var existingBook = await repository.GetByFilterAsync(
                b => b.Id == id,
                q => q
                    .Include(b => b.Genres)
                    .Include(b => b.AdditionalImages)
                    .Include(b => b.BookLanguages));

            if (existingBook == null)
            {
                return NotFound(new { Message = "Book not found" });
            }


            existingBook.Genres.Clear();

            if (await repository.IsExistAsync(b =>
                b.Title == book.Title &&
                b.AuthorId == book.AuthorId &&
                b.Id != id))
            {
                return Conflict(new
                {
                    Message = "A book with the same title and author already exists"
                });
            }

            // Update basic properties
            mapper.Map(book, existingBook);

            // Update genres
            existingBook.Genres.Clear();

            if (book.GenreIds != null && book.GenreIds.Any())
            {
                foreach (var genreId in book.GenreIds)
                {
                    var genre = await genreRepository.GetByIdAsync(genreId);

                    if (genre != null)
                    {
                        existingBook.Genres.Add(genre);
                    }
                }
            }

            // Update languages
            existingBook.BookLanguages.Clear();

            if (book.LanguageIds != null && book.LanguageIds.Any())
            {
                foreach (var languageId in book.LanguageIds)
                {
                    var language = await languageRepository.GetByIdAsync(languageId);

                    if (language != null)
                    {
                        existingBook.BookLanguages.Add(new BookLanguage
                        {
                            LanguageId = languageId,
                            Language = language
                        });
                    }
                }
            }

            // Update main image
            if (book.MainImage != null)
            {
                fileService.DeleteFile(existingBook.MainImageUrl);

                existingBook.MainImageUrl =
                    await fileService.SaveFileAsync(book.MainImage, "books");
            }

            // Update additional images
            if (book.AdditionalImages != null && book.AdditionalImages.Any())
            {
                // Delete old image files
                foreach (var image in existingBook.AdditionalImages)
                {
                    fileService.DeleteFile(image.Url);
                }

                existingBook.AdditionalImages.Clear();

                // Save new images
                foreach (var image in book.AdditionalImages)
                {
                    var imagePath = await fileService.SaveFileAsync(image, "books");

                    existingBook.AdditionalImages.Add(new Image
                    {
                        Url = imagePath
                    });
                }
            }

            existingBook.UpdatedAt = DateTime.UtcNow;

            repository.Update(existingBook);
            await repository.SaveChangesAsync();

            var response = mapper.Map<BookReturnDto>(existingBook);

            return Ok(new
            {
                Message = "Book updated successfully",
                Data = response
            });
        }

        //todo: authorize
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(Guid id)
        {
            var book = await repository.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound(new { Message = "Book not found" });
            }

            fileService.DeleteFile(book.MainImageUrl);

            foreach (var image in book.AdditionalImages)
            {
                fileService.DeleteFile(image.Url);
            }

            repository.Delete(id);
            await repository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Book deleted successfully"
            });
        }

        [HttpGet("filter")]
        public async Task<IActionResult> Filter([FromQuery] BookFilterDto filter)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Message = "Invalid filter data",
                    Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                });
            }
            var books = await repository.GetAllAsync(
                q => q
                    .Include(b => b.BookLanguages)
                    .ThenInclude(bl => bl.Language)
                    .Include(b => b.Genres)
                    .Include(b => b.AdditionalImages)
                    .Include(b => b.Author));

            IQueryable<Book> query = books.AsQueryable();

            // Search by book title
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(x =>
                    x.Title.ToLower().Contains(filter.Search.ToLower()) || x.Author.Name.ToLower().Contains(filter.Search.ToLower()));
            }

            // Author
            if (filter.AuthorId.HasValue)
            {
                query = query.Where(x => x.Author.Id == filter.AuthorId);
            }

            // Genres
            if (filter.GenreIds != null && filter.GenreIds.Any())
            {
                query = query.Where(x =>
                    x.Genres.Any(g => filter.GenreIds.Contains(g.Id)));
            }

            // Language
            if (filter.LanguageId.HasValue)
            {
                query = query.Where(x =>
                    x.BookLanguages.Any(bl => bl.LanguageId == filter.LanguageId));
            }

            // Page count
            if (filter.MinPages.HasValue)
            {
                query = query.Where(x => x.PageCount >= filter.MinPages);
            }

            if (filter.MaxPages.HasValue)
            {
                query = query.Where(x => x.PageCount <= filter.MaxPages);
            }

            // Published year
            if (filter.FromYear.HasValue)
            {
                query = query.Where(x => x.PublishedDate.Year >= filter.FromYear);
            }

            if (filter.ToYear.HasValue)
            {
                query = query.Where(x => x.PublishedDate.Year <= filter.ToYear);
            }

            //todo: implement after comment rating filter
            // Rating
            //if (filter.MinRating.HasValue)
            //{
            //    query = query.Where(x => x.Rating >= filter.MinRating);
            //}

            // Available
            if (filter.AvailableNow == true)
            {
                query = query.Where(x =>
                    !x.Borrowings.Any(b => b.ReturnedDate == null));
            }


            var result = mapper.Map<IEnumerable<BookReturnDto>>(query);

            if (!result.Any())
            {
                return NotFound(new { Message = "No books found matching the filter criteria" });
            }

            return Ok(result);
        }

        //reserving books
        [HttpPost("{id}/reserve")]
        public async Task<IActionResult> ReserveBook(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await borrowingService.BorrowBookAsync(userId, id);

            return Ok(new
            {
                Message = "Book borrowing suggestion created successfully. You may pick up your book in 24 hours"
            });
        }

        //returning books
        [HttpPost("{id}/return")]
        public async Task<IActionResult> ReturnBook(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await borrowingService.ReturnBookAsync(userId, id);
            return Ok(new
            {
                Message = "Book returned successfully."
            });
        }
    }
}
