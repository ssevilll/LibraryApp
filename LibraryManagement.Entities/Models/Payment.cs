using LibraryManagement.DataAccess.Enums;

namespace LibraryManagement.DataAccess.Models
{
    public class Payment : BaseEntity
    {

        public string UserId { get; set; } = null!;
        public AppUser User { get; set; } = null!;

        public decimal Amount { get; set; }

        public PaymentType Type { get; set; }

        public string Description { get; set; } = null!;

        public PaymentStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? TransactionId { get; set; }

        public string? CardLast4Digits { get; set; }
    }
}
