using LibraryManagement.Business.DTOs.ShelfDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraryManagement.API.Controllers
{
    public class ShelfController(
        IRepository<Shelf> shelfRepository,
        IRepository<Book> bookRepository,
        IRepository<ShelfBook> shelfBookRepository,
        UserManager<AppUser> userManager
        ) : BaseController
    {

        [HttpGet]
        public async Task<IActionResult> GetUserShelves()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var shelves = await shelfRepository.Query()
                .Where(x => x.AppUserId == user.Id)
                .Include(x => x.ShelfBooks)
                    .ThenInclude(sb => sb.Book)
                .ToListAsync();

            var result = shelves.Select(x => new ShelfReturnDto
            {
                Id = x.Id,
                Name = x.Name,
                BookCount = x.ShelfBooks.Count,

                PreviewImages = x.ShelfBooks
                    .Take(4)
                    .Select(sb => new ShelfPreviewDto
                    {
                        BookId = sb.BookId,
                        Image = sb.Book.MainImageUrl
                    })
                    .ToList(),

                Books = x.ShelfBooks.Select(sb => new ShelfBookReturnDto
                {
                    BookId = sb.BookId,
                    Title = sb.Book.Title,
                    Image = sb.Book.MainImageUrl,
                    Rating = sb.Book.Rating
                }).ToList()
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetShelf(Guid id)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var shelf = await shelfRepository.GetByFilterAsync(
                x => x.Id == id && x.AppUserId == user.Id,
                q => q.Include(s => s.ShelfBooks)
                      .ThenInclude(sb => sb.Book));

            if (shelf == null)
                return NotFound();

            var result = new ShelfReturnDto
            {
                Id = shelf.Id,
                Name = shelf.Name,
                BookCount = shelf.ShelfBooks.Count,
                PreviewImages = shelf.ShelfBooks
                    .Take(4)
                    .Select(sb => new ShelfPreviewDto
                    {
                        BookId = sb.BookId,
                        Image = sb.Book.MainImageUrl
                    })
                    .ToList(),

                Books = shelf.ShelfBooks.Select(sb => new ShelfBookReturnDto
                {
                    BookId = sb.BookId,
                    Title = sb.Book.Title,
                    Image = sb.Book.MainImageUrl,
                    Rating = sb.Book.Rating
                }).ToList()
            };

            return Ok(result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateShelf(CreateShelfDto dto)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            bool exists = await shelfRepository.IsExistAsync(x =>
                x.AppUserId == user.Id &&
                x.Name == dto.Name);

            if (exists)
                return BadRequest("You already have a shelf with this name.");

            var shelf = new Shelf
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                AppUserId = user.Id
            };

            await shelfRepository.AddAsync(shelf);
            await shelfRepository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Shelf created successfully."
            });
        }

        [Authorize]
        [HttpPost("{id}/books")]
        public async Task<IActionResult> AddBook(Guid id, AddBookToShelfDto dto)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var shelf = await shelfRepository.GetByFilterAsync(
                x => x.Id == id && x.AppUserId == user.Id);

            if (shelf == null)
                return NotFound("Shelf not found.");

            var book = await bookRepository.GetByIdAsync(dto.BookId);

            if (book == null)
                return NotFound("Book not found.");

            bool alreadyExists = await shelfBookRepository.IsExistAsync(x =>
                x.ShelfId == id &&
                x.BookId == dto.BookId);

            if (alreadyExists)
                return BadRequest("Book already exists in shelf.");

            await shelfBookRepository.AddAsync(new ShelfBook
            {
                Id = Guid.NewGuid(),
                ShelfId = id,
                BookId = dto.BookId
            });

            await shelfBookRepository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Book added to shelf."
            });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShelf(Guid id)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var shelf = await shelfRepository.GetByFilterAsync(
                x => x.Id == id &&
                     x.AppUserId == user.Id);

            if (shelf == null)
                return NotFound();

            shelfRepository.Remove(shelf);
            await shelfRepository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Shelf deleted."
            });
        }

        //todo: Add a method to remove a book from a shelf
        [HttpDelete("{shelfId}/books/{bookId}")]
        public async Task<IActionResult> RemoveBook(Guid shelfId, Guid bookId)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var shelf = await shelfRepository.GetByFilterAsync(
                x => x.Id == shelfId &&
                     x.AppUserId == user.Id);

            if (shelf == null)
                return NotFound();

            var shelfBook = await shelfBookRepository.GetByFilterAsync(
                x => x.ShelfId == shelfId &&
                     x.BookId == bookId);

            if (shelfBook == null)
                return NotFound();

            shelfBookRepository.Remove(shelfBook);
            await shelfBookRepository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Book removed."
            });
        }

        [Authorize]
        //todo: Add a method to rename a shelf
        [HttpPut("{id}")]
        public async Task<IActionResult> RenameShelf(Guid id, CreateShelfDto dto)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var shelf = await shelfRepository.GetByFilterAsync(
                x => x.Id == id &&
                     x.AppUserId == user.Id);

            if (shelf == null)
                return NotFound();

            shelf.Name = dto.Name;

            await shelfRepository.SaveChangesAsync();

            return Ok(new
            {
                Message = "Shelf updated."
            });
        }

        [Authorize]
        [HttpGet("{id}/books")]
        public async Task<IActionResult> GetShelfBooks(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var shelf = await shelfRepository.GetByFilterAsync(
                x => x.Id == id && x.AppUserId == userId,
                include: x => x.Include(s => s.ShelfBooks)
                               .ThenInclude(sb => sb.Book));

            if (shelf == null)
                return NotFound();

            return Ok(shelf.ShelfBooks.Select(sb => new
            {
                bookId = sb.Book.Id,
                title = sb.Book.Title,
                image = sb.Book.MainImageUrl
            }));
        }

    }
}