using LibraryManagement.Business.DTOs.StatisticsDTOs.AdminStatisticsDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class AdminStatisticsController(
        IRepository<Book> bookRepository,
        IRepository<Borrowing> borrowingRepository,
        IRepository<Library> libraryRepository,
        IRepository<AppUser> userRepository,
        IRepository<Payment> paymentRepository
    ) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetStatistics()
        {

            var totalBooks = await bookRepository
                .Query()
                .CountAsync();

            var borrowings = borrowingRepository.Query();

            var booksReserved = await borrowings
                .CountAsync();

            var pendingBorrows = await borrowings
                .CountAsync(x =>
                    x.BookStatus == DataAccess.Enums.BorrowStatus.Pending);

            var overdueBooks = await borrowings
                .CountAsync(x =>
                    x.BookStatus == DataAccess.Enums.BorrowStatus.Overdue);

            var activeMembers = await userRepository
                .Query()
                .CountAsync(x =>
                    x.EmailConfirmed);

            var activeLibraries = await libraryRepository
                .Query()
                .CountAsync();

            var paymentsCollected = await paymentRepository
                .Query()
                .SumAsync(x => x.Amount);

            var mostReservedGenre = await borrowingRepository
                .Query()
                .Include(x => x.Book)
                    .ThenInclude(x => x.Genres)
                .SelectMany(x => x.Book.Genres)
                .GroupBy(x => x.Name)
                .OrderByDescending(x => x.Count())
                .Select(x => x.Key)
                .FirstOrDefaultAsync();

            var oneYearAgo = DateTime.UtcNow.AddMonths(-11);

            var monthlyData = await borrowings
                .Where(x =>
                    x.BorrowedDate >= oneYearAgo)
                .GroupBy(x => new
                {
                    Year = x.BorrowedDate!.Value.Year,
                    Month = x.BorrowedDate!.Value.Month
                })
                .Select(x => new
                {
                    x.Key.Year,
                    x.Key.Month,
                    Count = x.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            var monthlyReservations = monthlyData
                .Select(x => new MonthlyReservationDto
                {
                    Month = new DateTime(
                        x.Year,
                        x.Month,
                        1)
                        .ToString("MMM"),

                    Count = x.Count
                })
                .ToList();

            var dto = new AdminStatisticsDto
            {
                BooksReserved = booksReserved,

                MostReservedGenre = mostReservedGenre,

                PaymentsCollected = paymentsCollected,

                ActiveLibraries = activeLibraries,

                ActiveMembers = activeMembers,

                BooksInCatalog = totalBooks,

                PendingBorrows = pendingBorrows,

                OverdueBooks = overdueBooks,

                MonthlyReservations = monthlyReservations
            };

            return Ok(
                ResponseModelHelper.CreateSuccessResponse(dto));
        }
    }
}
