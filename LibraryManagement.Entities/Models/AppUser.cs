using Microsoft.AspNetCore.Identity;

namespace LibraryManagement.DataAccess.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = null!;
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiry { get; set; }
        public decimal Balance { get; set; }
        public decimal Loan { get; set; } = 0;
        public bool IsSubscribed { get; set; }
        public List<RoomReservation> RoomReservations { get; set; } = new List<RoomReservation>();
        public List<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
        public List<Payment> Payments { get; set; } = new List<Payment>();
        public List<Comment> Comments { get; set; } = new List<Comment>();
        public List<Shelf> Shelves { get; set; } = new List<Shelf>();

        public List<Conversation> MemberConversations { get; set; } = new();

        public List<Conversation> LibrarianConversations { get; set; } = new();

        public List<Message> MessagesSent { get; set; } = new();
    }
}
