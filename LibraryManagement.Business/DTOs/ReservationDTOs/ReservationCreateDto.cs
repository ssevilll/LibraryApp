namespace LibraryManagement.Business.DTOs.ReservationDTOs
{
    public class ReservationCreateDto
    {
        public Guid StudyRoomId { get; set; }

        public DateTime ReservationDate { get; set; }

        public TimeSpan StartTime { get; set; }
    }
}
