namespace LibraryManagement.Presentation.Models
{
    public class UserStatisticsResponse
    {
        public bool Success { get; set; }
        public UserStatisticsDto Data { get; set; } = new();
    }

    public class UserStatisticsDto
    {
        public List<GenreStatisticsDto> GenreStatistics { get; set; } = new();
    }

    public class GenreStatisticsDto
    {
        public string Genre { get; set; } = null!;
        public int Count { get; set; }
    }
}
