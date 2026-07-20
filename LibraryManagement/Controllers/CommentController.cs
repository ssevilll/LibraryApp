using LibraryManagement.Business.DTOs.CommentDTOs;
using LibraryManagement.DataAccess.Enums;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    [Authorize]
    public class CommentController(
    IRepository<Comment> commentRepository,
    IRepository<Book> bookRepository,
    IRepository<Borrowing> borrowingRepository,
    UserManager<AppUser> userManager
        ) : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> AddComment(CommentCreateDto dto)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var bookExists = await bookRepository.IsExistAsync(b => b.Id == dto.BookId);

            if (!bookExists)
                return NotFound("Book not found.");

            if (dto.Rate < 1 || dto.Rate > 5)
                return BadRequest("Rating must be between 1 and 5.");

            // User must have borrowed and returned this book
            var hasBorrowed = await borrowingRepository.IsExistAsync(b =>
                b.BookId == dto.BookId &&
                b.UserId == user.Id &&
                (b.BookStatus == BorrowStatus.Borrowed || b.BookStatus == BorrowStatus.Returned));

            if (!hasBorrowed)
            {
                return BadRequest("You can only review books that you have borrowed.");
            }

            // User can only review once
            var alreadyReviewed = await commentRepository.IsExistAsync(c =>
                c.BookId == dto.BookId &&
                c.AppUserId == user.Id);

            if (alreadyReviewed)
            {
                return BadRequest("You have already reviewed this book.");
            }

            var comment = new Comment
            {
                Id = Guid.NewGuid(),
                BookId = dto.BookId,
                AppUserId = user.Id,
                Text = dto.Text,
                Rate = dto.Rate,
                CreatedAt = DateTime.UtcNow
            };

            await commentRepository.AddAsync(comment);
            await commentRepository.SaveChangesAsync();

            var comments = commentRepository.Query()
                .Where(c => c.BookId == dto.BookId);

            var book = await bookRepository.GetByIdAsync(dto.BookId);

            if (book == null)
                return NotFound("Book not found.");

            book.Rating = await comments
                .Select(c => (decimal?)c.Rate)
                .AverageAsync() ?? 0;

            await bookRepository.SaveChangesAsync();


            return Ok(new
            {
                Message = "Review submitted successfully."
            });
        }
    }
}
