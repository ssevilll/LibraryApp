namespace LibraryManagement.Business.DTOs.StatisticsDTOs.UserStatisticsDTOs
{
    public class UserStatisticsDto
    {
        public int TotalBorrowed { get; set; }

        public int BorrowedThisYear { get; set; }

        public int PagesRead { get; set; }

        public decimal AverageRating { get; set; }
        public int DifferenceFromLastYear { get; set; }

        public List<BooksPerMonthDto> BooksPerMonth { get; set; } = [];

        public List<GenreStatisticsDto> GenreStatistics { get; set; } = [];
    }
}
