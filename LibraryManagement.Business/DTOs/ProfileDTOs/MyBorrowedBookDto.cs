namespace LibraryManagement.Business.DTOs.ProfileDTOs
{
    public class MyBorrowedBookDto
    {
        public Guid Id { get; set; }

        public Guid BookId { get; set; }

        public string Title { get; set; }

        public string Author { get; set; }

        public string Image { get; set; }

        public DateTime? BorrowedDate { get; set; }

        public DateTime? DueDate { get; set; }

        public string Status { get; set; }

        public decimal Fine { get; set; }
    }
}
