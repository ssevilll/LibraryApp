using LibraryManagement.DataAccess.Enums;

namespace LibraryManagement.Business.DTOs.LibrarianDTOs
{
    public class LibrarianUpdateDto
    {
        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public decimal Salary { get; set; }

        public SalaryStatus SalaryStatus { get; set; }

        public bool IsBlocked { get; set; }

        public bool IsActive { get; set; }

        public Guid LibraryId { get; set; }
    }
}
