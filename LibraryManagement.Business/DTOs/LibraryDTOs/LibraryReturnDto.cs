using LibraryManagement.Business.DTOs.BookDTOs;
using LibraryManagement.Business.DTOs.LibrarianDTOs;
using LibraryManagement.Business.DTOs.StudyRoomDTOs;

namespace LibraryManagement.Business.DTOs.LibraryDTOs
{
    public class LibraryReturnDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;

        public List<BookReturnDto> Books { get; set; } = new();
        public List<LibrarianReturnDto> Librarians { get; set; } = new();
        public List<StudyRoomReturnDto> StudyRooms { get; set; } = new();
    }
}
