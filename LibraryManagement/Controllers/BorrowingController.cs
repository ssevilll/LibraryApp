using AutoMapper;
using LibraryManagement.Business.DTOs.BorrowingDTOs;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Enums;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;


namespace LibraryManagement.API.Controllers
{
    public class BorrowingController(
        IMapper mapper,
        IRepository<Borrowing> borrowingRepository,
        IRepository<Book> bookRepository,
        IRepository<AppUser> userRepository,
        UserManager<AppUser> userManager,
        EmailService emailService
        ) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAllBorrowings()
        {
            var borrowings = await borrowingRepository.GetAllAsync(
                q => q
                    .Include(b => b.Book)
                    .Include(b => b.User));

            var borrowingDtos = mapper.Map<List<BorrowingReturnDto>>(borrowings);
            return Ok(borrowingDtos);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBorrowing(Guid id, [FromBody] BorrowingUpdateDto borrowingDto)
        {
            var existingBorrowing = await borrowingRepository.GetByIdAsync(id);

            if (existingBorrowing == null)
            {
                return NotFound();
            }

            var user = await userManager.FindByIdAsync(existingBorrowing.UserId);

            if (borrowingDto.BookStatus == BorrowStatus.Returned)
            {
                existingBorrowing.ReturnedDate = DateTime.UtcNow;
                existingBorrowing.BookStatus = BorrowStatus.Returned;
                existingBorrowing.Book.InStock = true;
                existingBorrowing.Fine = (existingBorrowing.DueDate.Value < existingBorrowing.ReturnedDate.Value) ? (existingBorrowing.ReturnedDate.Value - existingBorrowing.DueDate.Value).Days * 1 : 0;
                user.Loan += existingBorrowing.Fine;
            }

            if (borrowingDto.BookStatus == BorrowStatus.Borrowed)
            {
                existingBorrowing.BookStatus = BorrowStatus.Borrowed;
                existingBorrowing.BorrowedDate = DateTime.UtcNow;
                existingBorrowing.DueDate = DateTime.UtcNow.AddDays(7); // Example: Set due date to 7 days from now
            }

            if (borrowingDto.BookStatus == BorrowStatus.Approved)
            {
                existingBorrowing.BookStatus = BorrowStatus.Approved;
                await emailService.SendEmailAsync(
                user.Email!,
                "Book Borrowing Approved",
                $@"
                <h2>Library Management</h2>
                <p>Your book borrowing request has been approved.</p>
                <p>You may now collect the book from the library within 24 hours.</p>
                <p>Thank you for using our library services!</p>
                ");

            }

            mapper.Map(borrowingDto, existingBorrowing);

            borrowingRepository.Update(existingBorrowing);
            await borrowingRepository.SaveChangesAsync();

            return NoContent();
        }

    }
}
