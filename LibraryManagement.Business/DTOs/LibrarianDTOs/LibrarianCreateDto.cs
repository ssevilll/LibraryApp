namespace LibraryManagement.Business.DTOs.LibrarianDTOs
{
    public class LibrarianCreateDto
    {
        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;

        public decimal Salary { get; set; }

        public Guid LibraryId { get; set; }
    }
}
