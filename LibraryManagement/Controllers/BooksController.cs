using AutoMapper;
using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Data;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraryManagement.API.Controllers
{
    public class BooksController(
        IRepository<Book> repository,
        IRepository<Genre> genreRepository,
        IRepository<Language> languageRepository,
        IRepository<AppUser> userRepository,
        IRepository<Comment> commentRepository,
        IRepository<Image> imageRepository,
        IRepository<Library> libraryRepository,
        IRepository<Author> authorRepository,
        IMapper mapper,
        IBorrowingService borrowingService,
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

            foreach (var book in result)
            {
                var author = await authorRepository.GetByIdAsync(book.AuthorId);
                var library = await libraryRepository.GetByIdAsync(book.LibraryId);
                book.AuthorName = author?.Name;
                book.LibraryName = library?.Name;
            }

            return Ok(ResponseModelHelper.CreateSuccessResponse(result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(Guid id)
        {
            var book = await repository.GetByFilterAsync(
                b => b.Id == id,
                q => q
                    .Include(b => b.Author)
                    .Include(b => b.Library)
                    .Include(b => b.BookLanguages)
                        .ThenInclude(bl => bl.Language)
                    .Include(b => b.Genres)
                    .Include(b => b.AdditionalImages)
                    .Include(b => b.Comments)
                        .ThenInclude(c => c.AppUser));

            if (book == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "Book not found."));
            }

            var result = mapper.Map<BookReturnDto>(book);
            var author =await authorRepository.GetByIdAsync(book.AuthorId);
            if (author == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "Author not found."));
            }
            result.AuthorName = author.Name;

            var library = await libraryRepository.GetByIdAsync(book.LibraryId);
            if (library == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "Library not found."));
            }
            result.LibraryName = library.Name;

            return Ok(ResponseModelHelper.CreateSuccessResponse(result));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> CreateBook([FromForm] BookCreateDto book)
        {
            if (book == null)
            {
                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>(
                        "Invalid book data."));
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

            if (book.MainImage != null)
            {
                newBook.MainImageUrl =
                    await fileService.SaveFileAsync(book.MainImage, "books");
            }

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
                ResponseModelHelper.CreateSuccessResponse(response));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(Guid id, [FromForm] BookUpdateDto book)
        {
            if (book == null)
            {
                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>("Invalid book data."));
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

            var existingBook = await repository.GetByFilterAsync(
                b => b.Id == id,
                q => q
                    .Include(b => b.Genres)
                    .Include(b => b.BookLanguages)
                    .Include(b => b.AdditionalImages));

            if (existingBook == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>("Book not found."));
            }

            if (await repository.IsExistAsync(b =>
                b.Title == book.Title &&
                b.AuthorId == book.AuthorId &&
                b.Id != id))
            {
                return Conflict(
                    ResponseModelHelper.CreateConflictResponse<string>(
                        "A book with the same title and author already exists."));
            }

            mapper.Map(book, existingBook);

            existingBook.UpdatedAt = DateTime.UtcNow;

            // Genres
            existingBook.Genres.Clear();

            foreach (var genreId in book.GenreIds.Distinct())
            {
                var genre = await genreRepository.GetByIdAsync(genreId);

                if (genre != null)
                    existingBook.Genres.Add(genre);
            }

            // Languages
            existingBook.BookLanguages.Clear();

            foreach (var languageId in book.LanguageIds.Distinct())
            {
                existingBook.BookLanguages.Add(new BookLanguage
                {
                    BookId = existingBook.Id,
                    LanguageId = languageId
                });
            }

            // Main image
            if (book.MainImage != null)
            {
                if (!string.IsNullOrWhiteSpace(existingBook.MainImageUrl))
                    fileService.DeleteFile(existingBook.MainImageUrl);

                existingBook.MainImageUrl =
                    await fileService.SaveFileAsync(book.MainImage, "books");
            }

            await repository.SaveChangesAsync();

            existingBook = await repository.GetByFilterAsync(
                b => b.Id == id,
                q => q
                    .Include(b => b.Author)
                    .Include(b => b.Library)
                    .Include(b => b.Genres)
                    .Include(b => b.BookLanguages)
                        .ThenInclude(bl => bl.Language)
                    .Include(b => b.AdditionalImages)
                    .Include(b => b.Comments)
                        .ThenInclude(c => c.AppUser));

            var response = mapper.Map<BookReturnDto>(existingBook);


            return Ok(ResponseModelHelper.CreateSuccessResponse(response));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(Guid id)
        {
            var book = await repository.GetByFilterAsync(
                b => b.Id == id,
                q => q.Include(b => b.AdditionalImages));

            if (book == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "Book not found."));
            }

            if (!string.IsNullOrEmpty(book.MainImageUrl))
            {
                fileService.DeleteFile(book.MainImageUrl);
            }

            foreach (var image in book.AdditionalImages)
            {
                fileService.DeleteFile(image.Url);
            }

            repository.Delete(id);
            await repository.SaveChangesAsync();

            return Ok(ResponseModelHelper.CreateSuccessResponse(new
            {
                Message = "Book deleted successfully."
            }));
        }

        [HttpPost("filter")]
        public async Task<IActionResult> Filter([FromBody] BookFilterDto filter)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>(errors));
            }

            var books = await repository.GetAllAsync(
                q => q
                    .Include(b => b.BookLanguages)
                        .ThenInclude(bl => bl.Language)
                    .Include(b => b.Genres)
                    .Include(b => b.AdditionalImages)
                    .Include(b => b.Author)
                    .Include(b => b.Borrowings));

            IQueryable<Book> query = books.AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(x =>
                    x.Title.ToLower().Contains(filter.Search.ToLower()) ||
                    x.Author.Name.ToLower().Contains(filter.Search.ToLower()));
            }

            // Author
            if (filter.AuthorId.HasValue)
            {
                query = query.Where(x => x.AuthorId == filter.AuthorId);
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
                    x.BookLanguages.Any(bl =>
                        bl.LanguageId == filter.LanguageId));
            }

            // Page Count
            if (filter.MinPages.HasValue)
            {
                query = query.Where(x =>
                    x.PageCount >= filter.MinPages.Value);
            }

            if (filter.MaxPages.HasValue)
            {
                query = query.Where(x =>
                    x.PageCount <= filter.MaxPages.Value);
            }

            // Published Year
            if (filter.FromYear.HasValue)
            {
                query = query.Where(x =>
                    x.PublishedDate.Year >= filter.FromYear.Value);
            }

            if (filter.ToYear.HasValue)
            {
                query = query.Where(x =>
                    x.PublishedDate.Year <= filter.ToYear.Value);
            }

            // Available now
            if (filter.AvailableNow == true)
            {
                query = query.Where(x => x.InStock == true);
            }

            // Rating
            if (filter.MinRating.HasValue)
            {
                query = query.Where(x => x.Rating >= (decimal)filter.MinRating.Value);
            }

            if (filter.GenreNames != null && filter.GenreNames.Any())
            {
                query = query.Where(x =>
                    x.Genres.Any(g => filter.GenreNames.Contains(g.Name)));
            }

            var result = mapper.Map<IEnumerable<BookReturnDto>>(query);

            if (!result.Any())
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "No books found matching the filter criteria."));
            }

            return Ok(ResponseModelHelper.CreateSuccessResponse(result));
        }

        [Authorize]
        [HttpPost("{id}/borrow")]
        public async Task<IActionResult> BorrowBook(Guid id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(
                        ResponseModelHelper.CreateBadRequestResponse<string>(
                            "User is not authenticated."));
                }

                await borrowingService.BorrowBookAsync(userId, id);

                return Ok(
                    ResponseModelHelper.CreateSuccessResponse(
                        "Borrowing request submitted successfully."
                    )
                );
            }
            catch (Exception ex)
            {
                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<object>(
                        ex.Message
                    )
                );
            }
        }

    }
}