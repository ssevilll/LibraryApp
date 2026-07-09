namespace LibraryManagement.Business.DTOs.ShelfDTOs
{
    public class ShelfBookReturnDto
    {
        public Guid BookId { get; set; }

        public string Title { get; set; } = null!;

        public string Image { get; set; } = null!;

        public decimal Rating { get; set; }
    }
}
