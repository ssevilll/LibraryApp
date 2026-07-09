namespace LibraryManagement.Business.DTOs.CommentDTOs
{
    public class CommentReturnDto
    {
        public string Text { get; set; } = null!;

        public int Rate { get; set; }

        public string UserName { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}
