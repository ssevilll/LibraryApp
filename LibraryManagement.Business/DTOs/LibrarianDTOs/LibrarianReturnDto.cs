namespace LibraryManagement.Business.DTOs.LibrarianDTOs
{
    public class LibrarianReturnDto
    {
        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public decimal Salary { get; set; }

        public bool IsBlocked { get; set; }

        public bool IsActive { get; set; }

        public string LibraryName { get; set; } = null!;
    }
}
