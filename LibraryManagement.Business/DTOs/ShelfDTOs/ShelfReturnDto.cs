namespace LibraryManagement.Business.DTOs.ShelfDTOs
{
    public class ShelfReturnDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public int BookCount { get; set; }

        public List<ShelfPreviewDto> PreviewImages { get; set; } = [];

        public List<ShelfBookReturnDto> Books { get; set; }
    }
}
