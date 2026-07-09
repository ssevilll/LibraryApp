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
                existingBorrowing.Fine = (existingBorrowing.DueDate.Value < existingBorrowing.ReturnedDate.Value) ? (existingBorrowing.ReturnedDate.Value - existingBorrowing.DueDate.Value).Days * 1 : 0;
                user.Loan += existingBorrowing.Fine;
                existingBorrowing.Book.InStock = true;
                if (existingBorrowing.Fine > 0)
                {
                    await emailService.SendEmailAsync(
                        user.Email!,
                        "Book Returned with Fine",
                        $@"
                        <h2>Library Management</h2>
                        <p>You have successfully returned {existingBorrowing.Book.Title}.</p>
                        <p>Your fine for this borrowing is: ${existingBorrowing.Fine}</p>
                        <p>Please settle your fine at the earliest convenience.</p>
                        <p>Thank you for using our library services!</p>
                        ");
                }
                else
                {
                    await emailService.SendEmailAsync(
                        user.Email!,
                        "Book Returned Confirmation",
                        $@"
                        <h2>Library Management</h2>
                        <p>You have successfully returned {existingBorrowing.Book.Title}.</p>
                        <p>Thank you for using our library services!</p>
                        ");
                }
                await emailService.SendEmailAsync(
                    user.Email!,
                    "Book Returned Confirmation",
                    $@"
                    <h2>Library Management</h2>
                    <p>You have successfully returned {existingBorrowing.Book.Title}.</p>
                    <p>Your fine for this borrowing is: ${existingBorrowing.Fine}</p>
                    <p>Thank you for using our library services!</p>
                    ");
            }

            if (borrowingDto.BookStatus == BorrowStatus.Borrowed)
            {
                existingBorrowing.BookStatus = BorrowStatus.Borrowed;
                existingBorrowing.BorrowedDate = DateTime.UtcNow;
                existingBorrowing.DueDate = DateTime.UtcNow.AddDays(7); // Example: Set due date to 7 days from now
                existingBorrowing.Book.InStock = false;
                await emailService.SendEmailAsync(
                    user.Email!,
                    "Book Borrowing Confirmation",
                    $@" 
                     <h2>Library Management</h2>
                        <p>You have borrowed {existingBorrowing.Book.Title}</p>
                        <p>Please return the book by {existingBorrowing.DueDate.Value.ToString("MMMM dd, yyyy")} to avoid any late fees.</p>
                        <p>Thank you for using our library services!</p>
                    ");
                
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

            if (borrowingDto.BookStatus == BorrowStatus.Cancelled)
            {
                existingBorrowing.BookStatus = BorrowStatus.Cancelled;
                existingBorrowing.Book.InStock = true;
                await emailService.SendEmailAsync(
                user.Email!,
                "Book Borrowing Cancelled",
                $@"
                <h2>Library Management</h2>
                <p>Your book borrowing request has been cancelled.</p>
                <p>If you have any questions, please contact the library staff.</p>
                <p>Thank you for using our library services!</p>
                ");
            }

            if (borrowingDto.BookStatus == BorrowStatus.Overdue)
            {
                existingBorrowing.BookStatus = BorrowStatus.Overdue;
                existingBorrowing.Fine = (DateTime.UtcNow - existingBorrowing.DueDate.Value).Days * 1;
                user.Loan += existingBorrowing.Fine;
                await emailService.SendEmailAsync(
                user.Email!,
                "Book Borrowing Overdue",
                $@"
                <h2>Library Management</h2>
                <p>Your borrowed book is overdue.</p>
                <p>Please return the book as soon as possible to avoid further fines.</p>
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
