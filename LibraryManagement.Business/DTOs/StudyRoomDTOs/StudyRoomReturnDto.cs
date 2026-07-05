namespace LibraryManagement.Business.DTOs.StudyRoomDTOs
{
    public class StudyRoomReturnDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; }
    }
}