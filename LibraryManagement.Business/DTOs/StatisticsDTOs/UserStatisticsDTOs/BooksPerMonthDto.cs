namespace LibraryManagement.Business.DTOs.StatisticsDTOs.UserStatisticsDTOs
{
    public class BooksPerMonthDto
    {
        public string Month { get; set; } = null!;

        public int Count { get; set; }
    }
}
