namespace LibraryManagement.DataAccess.Models
{
    public class Librarian: AuditableEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public bool IsBlocked { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public Guid LibraryId { get; set; }
        public Library Library { get; set; } = null!;
    }
}
