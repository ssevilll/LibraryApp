using LibraryManagement.Business.DTOs.StatisticsDTOs.UserStatisticsDTOs;
using LibraryManagement.Business.Helpers;
using LibraryManagement.DataAccess.Interface;
using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers
{
    [Authorize(Roles = "MEMBER")]
    public class UserStatisticsController(
        IRepository<Borrowing> borrowingRepository,
        IRepository<Comment> commentRepository,
        UserManager<AppUser> userManager
        ) : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetStatistics()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var borrowings = borrowingRepository.Query()
                .Where(x => x.BorrowedDate != null)
                .Where(x => x.UserId == user.Id);

            var totalBorrowed = await borrowings
                .CountAsync();

            var currentYear = DateTime.UtcNow.Year;

            var borrowedThisYear = await borrowings.CountAsync(x => x.BorrowedDate != null &&
                 x.BorrowedDate.Value.Year == currentYear);

            var pagesRead = await borrowingRepository.Query()
                .Where(x => x.UserId == user.Id && x.ReturnedDate != null)
                .Include(x => x.Book)
                .SumAsync(x => x.Book.PageCount);

            var ratings = commentRepository.Query()
                .Where(x => x.AppUserId == user.Id);

            decimal averageRating = 0;

            if (await ratings.AnyAsync())
            {
                averageRating = ratings.Sum(x => x.Rate) / await ratings.CountAsync();
            }

            var oneYearAgo = DateTime.UtcNow.AddMonths(-11);

            var rawBooksPerMonth = await borrowings
                .Where(x => x.BorrowedDate >= oneYearAgo)
                .GroupBy(x => new
                {
                    Year = x.BorrowedDate!.Value.Year,
                    Month = x.BorrowedDate!.Value.Month
                })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Count = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            var startMonth = new DateTime(
                DateTime.UtcNow.Year,
                DateTime.UtcNow.Month,
                1).AddMonths(-11);

            var booksPerMonth = Enumerable
                .Range(0, 12)
                .Select(i =>
                {
                    var month = startMonth.AddMonths(i);

                    var data = rawBooksPerMonth.FirstOrDefault(x =>
                        x.Year == month.Year &&
                        x.Month == month.Month);

                    return new BooksPerMonthDto
                    {
                        Month = month.ToString("MMM"),
                        Count = data?.Count ?? 0
                    };
                })
                .ToList();

            var genreStatistics = await borrowingRepository.Query()
                .Where(x => x.UserId == user.Id)
                .Where(x => x.BorrowedDate != null)
                .Include(x => x.Book)
                    .ThenInclude(b => b.Genres)
                .SelectMany(x => x.Book.Genres)
                .GroupBy(g => g.Name)
                .Select(g => new GenreStatisticsDto
                {
                    Genre = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToListAsync();

            var lastYear = currentYear - 1;

            var borrowedLastYear = await borrowings.CountAsync(x => x.BorrowedDate != null &&
                 x.BorrowedDate.Value.Year == lastYear);


            var dto = new UserStatisticsDto
            {
                TotalBorrowed = totalBorrowed,
                BorrowedThisYear = borrowedThisYear,
                PagesRead = pagesRead,
                AverageRating = Math.Round(averageRating, 1),
                BooksPerMonth = booksPerMonth,
                GenreStatistics = genreStatistics,
                DifferenceFromLastYear = borrowedThisYear - borrowedLastYear
            };

            return Ok(
                ResponseModelHelper.CreateSuccessResponse(dto));
        }
    }
}
