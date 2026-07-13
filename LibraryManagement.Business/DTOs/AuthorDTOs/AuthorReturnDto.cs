using LibraryManagement.Business.DTOs.BookDTOs;

namespace LibraryManagement.Business.DTOs.AuthorDTOs
{
    public class AuthorReturnDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public List<BookReturnDto> Books { get; set; } = new List<BookReturnDto>();
    }
}
