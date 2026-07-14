using LibraryManagement.DataAccess.Enums;

namespace LibraryManagement.DataAccess.Models
{
    public class Librarian : AuditableEntity
    {
        public string UserId { get; set; } = null!;
        public AppUser User { get; set; } = null!;

        public decimal Salary { get; set; }

        public SalaryStatus SalaryStatus { get; set; }

        public bool IsBlocked { get; set; }
        public bool IsActive { get; set; }

        public Guid LibraryId { get; set; }
        public Library Library { get; set; } = null!;
    }
}
