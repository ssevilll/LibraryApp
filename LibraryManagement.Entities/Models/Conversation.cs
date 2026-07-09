namespace LibraryManagement.DataAccess.Models
{
    public class Conversation : BaseEntity
    {

        public string MemberId { get; set; } = null!;
        public AppUser Member { get; set; } = null!;

        public string LibrarianId { get; set; } = null!;
        public AppUser Librarian { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<Message> Messages { get; set; } = new();
    }
}
