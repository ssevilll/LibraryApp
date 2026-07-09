namespace LibraryManagement.Business.DTOs.StatisticsDTOs.AdminStatisticsDTOs
{
    public class AdminStatisticsDto
    {
        public int BooksReserved { get; set; }

        public string? MostReservedGenre { get; set; }

        public decimal PaymentsCollected { get; set; }

        public int ActiveLibraries { get; set; }

        public int ActiveMembers { get; set; }

        public int BooksInCatalog { get; set; }

        public int PendingBorrows { get; set; }

        public int OverdueBooks { get; set; }


        public List<MonthlyReservationDto> MonthlyReservations { get; set; } = [];
    }
}
