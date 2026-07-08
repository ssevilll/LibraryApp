using LibraryManagement.DataAccess.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.DataAccess.Models
{
    public class Borrowing : BaseEntity
    {
        public Guid BookId { get; set; }
        public Book Book { get; set; } = null!;

        public string UserId { get; set; } = null!;
        public AppUser User { get; set; } = null!;

        public DateTime? BorrowedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ReturnedDate { get; set; }

        public BorrowStatus BookStatus { get; set; }

        public decimal Fine { get; set; }

        [NotMapped]
        public bool IsReturned => ReturnedDate.HasValue;

        [NotMapped]
        public BorrowStatus CurrentStatus
        {
            get
            {
                if (BookStatus == BorrowStatus.Returned)
                    return BorrowStatus.Returned;

                if (BookStatus == BorrowStatus.Cancelled)
                    return BorrowStatus.Cancelled;

                if (BookStatus == BorrowStatus.Approved)
                    return BorrowStatus.Approved;

                if (BookStatus == BorrowStatus.Pending)
                    return BorrowStatus.Pending;

                if (BookStatus == BorrowStatus.Borrowed &&
                    DueDate.HasValue &&
                    DueDate.Value < DateTime.UtcNow)
                {
                    return BorrowStatus.Overdue;
                }

                return BookStatus;
            }
        }
    }
}
