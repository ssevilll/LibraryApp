using LibraryManagement.Business.DTOs.CommentDTOs;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    public class CommentController(
        IRepository<Comment> commentRepository,
        IRepository<Book> bookRepository,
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

            return Ok(new
            {
                Message = "Review submitted successfully."
            });
        }
    }
}
