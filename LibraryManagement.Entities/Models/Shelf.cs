namespace LibraryManagement.DataAccess.Models
{
    public class Shelf: BaseEntity
    {
        public string Name { get; set; } = null!;

        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;

        public List<ShelfBook> ShelfBooks { get; set; } = [];
    }
}
