namespace LibraryManagement.Business.DTOs.CommentDTOs
{
    public class CommentCreateDto
    {
        public Guid BookId { get; set; }

        public string Text { get; set; } = null!;

        public int Rate { get; set; }
    }
}
