namespace LibraryManagement.Business.DTOs.StatisticsDTOs.LibrarianStatisticsDTOs
{
    public class LibrarianStatisticsDto
    {
        public int BooksInBranch { get; set; }

        public int Members { get; set; }

        public int PendingBorrows { get; set; }

        public int Overdue { get; set; }

        public int PendingReservations { get; set; }

        public int TotalReservations { get; set; }

        public int BorrowsOnRecord { get; set; }

        public decimal FinesOutstanding { get; set; }

        public List<MonthlyReservationDto> MonthlyReservations { get; set; } = [];

        public List<BorrowingStatusDto> BorrowingStatuses { get; set; } = [];

        public List<GenreBorrowingDto> TopGenresBorrowed { get; set; } = [];
    }
}
