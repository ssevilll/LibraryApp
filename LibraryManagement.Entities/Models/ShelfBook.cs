namespace LibraryManagement.DataAccess.Models
{
    public class ShelfBook : BaseEntity
    {
        public Guid ShelfId { get; set; }
        public Shelf Shelf { get; set; } = null!;

        public Guid BookId { get; set; }
        public Book Book { get; set; } = null!;
    }
}
