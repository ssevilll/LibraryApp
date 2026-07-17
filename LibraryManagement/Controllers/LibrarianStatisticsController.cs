using LibraryManagement.Business.DTOs.StatisticsDTOs.LibrarianStatisticsDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.DataAccess.Enums;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    [Authorize(Roles = "LIBRARIAN")]
    public class LibrarianStatisticsController(
        IRepository<Librarian> librarianRepository,
        IRepository<Book> bookRepository,
        IRepository<Borrowing> borrowingRepository,
        IRepository<AppUser> userRepository,
        UserManager<AppUser> userManager
    ) : BaseController
    {

        [HttpGet]
        public async Task<IActionResult> GetStatistics()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized(
                    ResponseModelHelper.CreateBadRequestResponse<object>(
                        "Unauthorized."));
            }

            var librarian = await librarianRepository.GetByFilterAsync(
                l => l.UserId == user.Id);

            if (librarian == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<object>(
                        "Librarian profile not found."));
            }

            var libraryId = librarian.LibraryId;

            var borrowings = borrowingRepository.Query()
                .Where(x => x.BookStatus != BorrowStatus.Cancelled || x.BookStatus == BorrowStatus.Pending)
                .Where(x => x.Book.LibraryId == libraryId);

            var booksInBranch = await bookRepository.Query()
                .CountAsync(x => x.LibraryId == libraryId);

            var members = await userRepository.Query()
                .Distinct()
                .CountAsync();

            var pendingBorrows = await borrowings
                .CountAsync(x => x.BookStatus == BorrowStatus.Pending);

            var overdue = await borrowings
                .CountAsync(x => x.BookStatus == BorrowStatus.Overdue);

            var pendingReservations = pendingBorrows;

            var totalReservations = await borrowings.CountAsync();

            var borrowsOnRecord = await borrowings.CountAsync();

            var finesOutstanding = await borrowings
                .Where(x => x.Fine > 0)
                .SumAsync(x => x.Fine);

            var oneYearAgo = DateTime.UtcNow.AddMonths(-11);

            var monthlyReservations = await borrowings
                .Where(x => x.BorrowedDate >= oneYearAgo)
                .GroupBy(x => new
                {
                    x.BorrowedDate.Value.Year,
                    x.BorrowedDate.Value.Month
                })
                .Select(g => new MonthlyReservationDto
                {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM"),
                    Count = g.Count()
                })
                .ToListAsync();

            var borrowingStatuses = await borrowings
                .GroupBy(x => x.BookStatus)
                .Select(g => new BorrowingStatusDto
                {
                    Status = g.Key.ToString(),
                    Count = g.Count()
                })
                .ToListAsync();

            var topGenres = await borrowings
                .Include(x => x.Book)
                    .ThenInclude(b => b.Genres)
                .SelectMany(x => x.Book.Genres)
                .GroupBy(x => x.Name)
                .Select(g => new GenreBorrowingDto
                {
                    Genre = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToListAsync();

            var dto = new LibrarianStatisticsDto
            {
                BooksInBranch = booksInBranch,
                Members = members,
                PendingBorrows = pendingBorrows,
                Overdue = overdue,
                PendingReservations = pendingReservations,
                TotalReservations = totalReservations,
                BorrowsOnRecord = borrowsOnRecord,
                FinesOutstanding = finesOutstanding,
                MonthlyReservations = monthlyReservations,
                BorrowingStatuses = borrowingStatuses,
                TopGenresBorrowed = topGenres
            };

            return Ok(ResponseModelHelper.CreateSuccessResponse(dto));
        }
    }
}
