namespace LibraryManagement.Business.DTOs.StudyRoomDTOs
{
    public class StudyRoomUpdateDto
    {
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; }
        public Guid LibraryId { get; set; }

        public List<Guid> AmenityIds { get; set; } = new();
    }
}
