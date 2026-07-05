using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.DataAccess.Models
{
    public class Borrowing : BaseEntity
    {
        public Guid BookId { get; set; }
        public string UserId { get; set; } = null!;
        public DateTime BorrowedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnedDate { get; set; }

        [NotMapped]
        public bool IsReturned => ReturnedDate.HasValue;
        public string BookStatus { get; set; } = "Pending"; // e.g., "Pending", "Returned", "Overdue", "Cancelled"

    }
}
