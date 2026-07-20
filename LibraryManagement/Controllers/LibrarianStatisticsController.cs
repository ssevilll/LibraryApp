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
        IRepository<StudyRoom> roomRepository,
        IRepository<RoomReservation> reservationRepository,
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
                .Where(x =>
                    x.Book.LibraryId == libraryId &&
                    (
                        x.BookStatus == BorrowStatus.Borrowed ||
                        x.BookStatus == BorrowStatus.Returned ||
                        x.BookStatus == BorrowStatus.Overdue
                    )
                );

            var booksInBranch = await bookRepository.Query()
                .CountAsync(x => x.LibraryId == libraryId);

            var members = await userRepository.Query()
                .Distinct()
                .CountAsync();

            var pendingBorrows = await borrowingRepository.Query()
                .CountAsync(x => x.BookStatus == BorrowStatus.Pending && x.Book.LibraryId == libraryId);

            var overdue = await borrowingRepository.Query()
                .CountAsync(x => x.BookStatus == BorrowStatus.Overdue && x.Book.LibraryId == libraryId);

            var pendingReservations = await roomRepository.Query()
                .Where(x => x.LibraryId == libraryId)
                .CountAsync();

            var totalReservations = await reservationRepository.Query()
                .Where(x => x.StudyRoom.LibraryId == libraryId)
                .CountAsync();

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

            var topGenres = await borrowingRepository.Query()
                .Where(x =>
                    x.Book.LibraryId == libraryId &&
                    x.BookStatus != BorrowStatus.Cancelled &&
                    (
                        x.BookStatus == BorrowStatus.Borrowed ||
                        x.BookStatus == BorrowStatus.Returned ||
                        x.BookStatus == BorrowStatus.Overdue
                    )
                )
                .SelectMany(x => x.Book.Genres)
                .GroupBy(g => g.Name)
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
