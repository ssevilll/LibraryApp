namespace LibraryManagement.Business.DTOs.StudyRoomDTOs
{
    public class StudyRoomFilterDto
    {
        public Guid? LibraryId { get; set; }
        public int? MinCapacity { get; set; }
        public List<Guid>? AmenityIds { get; set; }
        public DateOnly? Date { get; set; }
        public bool? AvailableOnly { get; set; }
    }
}
