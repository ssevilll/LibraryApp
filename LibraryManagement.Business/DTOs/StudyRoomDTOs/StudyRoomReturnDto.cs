namespace LibraryManagement.Business.DTOs.StudyRoomDTOs
{
    public class StudyRoomReturnDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;

        public int Capacity { get; set; }

        public bool IsAvailable { get; set; }

        public Guid LibraryId { get; set; }

        public string LibraryName { get; set; } = null!;

        public List<Guid> AmenityIds { get; set; } = new();

        public List<string> Amenities { get; set; } = new();
    }
}