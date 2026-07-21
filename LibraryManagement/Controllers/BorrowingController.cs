using AutoMapper;
using LibraryManagement.Business.DTOs.BorrowingDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Business.Services;
using LibraryManagement.DataAccess.Enums;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    public class BorrowingController(
        IMapper mapper,
        IRepository<Borrowing> borrowingRepository,
        IRepository<Book> bookRepository,
        IRepository<AppUser> userRepository,
        UserManager<AppUser> userManager,
        IEmailService emailService
    ) : BaseController
    {
        [Authorize(Roles = "ADMIN,LIBRARIAN")]
        [HttpGet]
        public async Task<IActionResult> GetAllBorrowings()
        {
            var borrowings = await borrowingRepository.GetAllAsync(
                q => q
                    .Include(b => b.Book)
                        .ThenInclude(b => b.Library)
                    .Include(b => b.User));

            var borrowingDtos = mapper.Map<List<BorrowingReturnDto>>(borrowings);

            return Ok(
                ResponseModelHelper.CreateSuccessResponse(borrowingDtos));
        }

        [Authorize(Roles = "ADMIN,LIBRARIAN")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBorrowing(Guid id, [FromBody] BorrowingUpdateDto borrowingDto)
        {
            if (borrowingDto == null)
            {
                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<string>(
                        "Request body cannot be null."));
            }

            var existingBorrowing =
                await borrowingRepository.GetByFilterAsync(
                    b => b.Id == id,
                    q => q.Include(x => x.Book));

            if (existingBorrowing == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "Borrowing record not found."));
            }

            var user =
                await userManager.FindByIdAsync(
                    existingBorrowing.UserId);

            if (user == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<string>(
                        "User not found."));
            }

            var newStatus = borrowingDto.BookStatus;

            // -------------------------
            // APPROVED
            // -------------------------
            if (newStatus == BorrowStatus.Approved)
            {
                existingBorrowing.BookStatus =
                    BorrowStatus.Approved;

                existingBorrowing.Book.InStock = false;

                await emailService.SendEmailAsync(
                    user.Email!,
                    "Book Borrowing Approved",
                    $@"
            <h2>Library Management</h2>
            <p>Your borrowing request has been approved.</p>
            <p>Please collect your book from the library within 24 hours.</p>
            <p>Late fee is $1 per late day.</p>");
            }

            // -------------------------
            // BORROWED
            // -------------------------
            else if (newStatus == BorrowStatus.Borrowed)
            {
                existingBorrowing.BookStatus =
                    BorrowStatus.Borrowed;

                existingBorrowing.BorrowedDate =
                    DateTime.UtcNow;

                existingBorrowing.DueDate =
                    DateTime.UtcNow.AddDays(5);

                existingBorrowing.Book.InStock = false;

                await emailService.SendEmailAsync(
                    user.Email!,
                    "Book Borrowing Confirmation",
                    $@"
            <h2>Library Management</h2>
            <p>You have borrowed {existingBorrowing.Book.Title}.</p>
            <p>
                Please return the book by
                {existingBorrowing.DueDate.Value:MMMM dd, yyyy}.
            </p>
            <p>
                Please remember to return the book on time
                to avoid any late fees.
            </p>
            <p>Late fee is $1 per late day.</p>");
            }

            // -------------------------
            // OVERDUE
            // -------------------------
            else if (newStatus == BorrowStatus.Overdue)
            {
                existingBorrowing.BookStatus =
                    BorrowStatus.Overdue;

                if (existingBorrowing.DueDate.HasValue)
                {
                    var overdueDays =
                        (DateTime.UtcNow -
                         existingBorrowing.DueDate.Value).Days;

                    existingBorrowing.Fine =
                        Math.Max(0, overdueDays);
                }
                else
                {
                    existingBorrowing.Fine = 0;
                }

                user.Loan += existingBorrowing.Fine;

                await emailService.SendEmailAsync(
                    user.Email!,
                    "Book Borrowing Overdue",
                    $@"
            <h2>Library Management</h2>
            <p>Your borrowed book is overdue.</p>
            <p>
                Your current fine is:
                ${existingBorrowing.Fine:F2}
            </p>
            <p>
                Please return the book as soon as possible
                to avoid further fines.
            </p>");
            }

            // -------------------------
            // RETURNED
            // -------------------------
            else if (newStatus == BorrowStatus.Returned)
            {
                existingBorrowing.ReturnedDate =
                    DateTime.UtcNow;

                existingBorrowing.BookStatus =
                    BorrowStatus.Returned;

                if (existingBorrowing.DueDate.HasValue)
                {
                    var lateDays =
                        (
                            existingBorrowing.ReturnedDate.Value -
                            existingBorrowing.DueDate.Value
                        ).Days;

                    existingBorrowing.Fine =
                        Math.Max(0, lateDays);
                }
                else
                {
                    existingBorrowing.Fine = 0;
                }

                user.Loan += existingBorrowing.Fine;

                existingBorrowing.Book.InStock = true;

                await emailService.SendEmailAsync(
                    user.Email!,
                    "Book Returned Confirmation",
                    $@"
            <h2>Library Management</h2>
            <p>
                You have successfully returned
                {existingBorrowing.Book.Title}.
            </p>
            <p>
                Your fine is:
                ${existingBorrowing.Fine:F2}
            </p>
            <p>
                Thank you for using our library services!
            </p>");
            }

            // -------------------------
            // CANCELLED
            // -------------------------
            else if (newStatus == BorrowStatus.Cancelled)
            {
                existingBorrowing.BookStatus =
                    BorrowStatus.Cancelled;

                existingBorrowing.Book.InStock = true;

                await emailService.SendEmailAsync(
                    user.Email!,
                    "Book Borrowing Cancelled",
                    $@"
            <h2>Library Management</h2>
            <p>
                Your borrowing request has been cancelled.
            </p>
            <p>
                Please contact our support for further assistance.
            </p>");
            }

            // -------------------------
            // PENDING
            // -------------------------
            else if (newStatus == BorrowStatus.Pending)
            {
                existingBorrowing.BookStatus =
                    BorrowStatus.Pending;
            }

            borrowingRepository.Update(existingBorrowing);

            await borrowingRepository.SaveChangesAsync();

            var response =
                mapper.Map<BorrowingReturnDto>(
                    existingBorrowing);

            return Ok(
                ResponseModelHelper.CreateSuccessResponse(
                    response));
        }

    }
}