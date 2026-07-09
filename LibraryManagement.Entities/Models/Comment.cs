namespace LibraryManagement.DataAccess.Models
{
    public class Comment : AuditableEntity
    {
        public string Text { get; set; } = null!;
        public int Rate { get; set; }
        public Guid BookId { get; set; }
        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;
    }
}
