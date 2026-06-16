using LibraryManagement.Business.DTOs.BookDTOs;

namespace LibraryManagement.Business.DTOs.LibraryDTOs
{
    public class LibraryReturnDto
    {
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public List<BookReturnDto> Books { get; set; } = new List<BookReturnDto>();
    }
}
