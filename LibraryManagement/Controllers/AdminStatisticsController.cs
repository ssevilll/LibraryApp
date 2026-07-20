using LibraryManagement.Business.DTOs.StatisticsDTOs.AdminStatisticsDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.DataAccess.Enums;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    public class AdminStatisticsController(
        IRepository<Book> bookRepository,
        IRepository<Borrowing> borrowingRepository,
        IRepository<Library> libraryRepository,
        IRepository<AppUser> userRepository,
        IRepository<Payment> paymentRepository
    ) : BaseController
    {
        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> GetStatistics()
        {

            var totalBooks = await bookRepository
                .Query()
                .CountAsync();

            var borrowings = borrowingRepository.Query();

            var booksReserved = await borrowings
                .Where(x =>
                    x.BookStatus != BorrowStatus.Cancelled &&
                    x.BookStatus != BorrowStatus.Pending)
                .CountAsync();

            var pendingBorrows = await borrowings
                .CountAsync(x =>
                    x.BookStatus == BorrowStatus.Pending);

            var overdueBooks = await borrowings
                .CountAsync(x =>
                    x.BookStatus == BorrowStatus.Overdue);

            var activeMembers = await userRepository
                .Query()
                .CountAsync(x =>
                    x.EmailConfirmed);

            var activeLibraries = await libraryRepository
                .Query()
                .CountAsync();

            var paymentsCollected = await paymentRepository
                .Query()
                .Where(x => x.Type == PaymentType.Loan)
                .SumAsync(x => x.Amount);

            var mostReservedGenre = await borrowingRepository
                .Query()
                .Where(x => x.BookStatus == BorrowStatus.Borrowed || x.BookStatus == BorrowStatus.Returned)
                .Include(x => x.Book)
                    .ThenInclude(x => x.Genres)
                .SelectMany(x => x.Book.Genres)
                .GroupBy(x => x.Name)
                .OrderByDescending(x => x.Count())
                .Select(x => x.Key)
                .FirstOrDefaultAsync();

            var startMonth = new DateTime(
                DateTime.UtcNow.Year,
                DateTime.UtcNow.Month,
                1).AddMonths(-11);

            var monthlyData = await borrowings
                .Where(x =>
                    x.BorrowedDate.HasValue &&
                    x.BorrowedDate.Value >= startMonth &&
                    (x.BookStatus == BorrowStatus.Borrowed || x.BookStatus == BorrowStatus.Returned))
                .GroupBy(x => new
                {
                    x.BorrowedDate!.Value.Year,
                    x.BorrowedDate!.Value.Month
                })
                .Select(x => new
                {
                    x.Key.Year,
                    x.Key.Month,
                    Count = x.Count()
                })
                .ToListAsync();

            var monthlyReservations = Enumerable
                .Range(0, 12)
                .Select(i =>
                {
                    var month = startMonth.AddMonths(i);

                    var data = monthlyData.FirstOrDefault(x =>
                        x.Year == month.Year &&
                        x.Month == month.Month);

                    return new MonthlyReservationDto
                    {
                        Month = month.ToString("MMM"),
                        Count = data?.Count ?? 0
                    };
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
