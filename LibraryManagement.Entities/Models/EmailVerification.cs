namespace LibraryManagement.DataAccess.Models
{
    public class EmailVerification
    {
        public Guid Id { get; set; }

        public string UserId { get; set; } = null!;
        public AppUser User { get; set; } = null!;

        public string Code { get; set; } = null!; // 6-digit code

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
