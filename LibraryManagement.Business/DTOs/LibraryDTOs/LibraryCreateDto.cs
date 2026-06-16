namespace LibraryManagement.Business.DTOs.LibraryDTOs
{
    public class LibraryCreateDto
    {
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
