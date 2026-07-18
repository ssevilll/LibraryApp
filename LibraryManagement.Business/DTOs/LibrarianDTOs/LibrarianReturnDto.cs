using LibraryManagement.DataAccess.Enums;

namespace LibraryManagement.Business.DTOs.LibrarianDTOs
{
    public class LibrarianReturnDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = null!;

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public decimal Salary { get; set; }

        public SalaryStatus SalaryStatus { get; set; }

        public bool IsBlocked { get; set; }

        public bool IsActive { get; set; }

        public Guid LibraryId { get; set; }

        public string LibraryName { get; set; } = null!;
        public bool HasPendingPayout { get; set; }
    }
}
