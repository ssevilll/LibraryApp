namespace LibraryManagement.Business.DTOs.ReservationDTOs
{
    public class ReservationCreateDto
    {
        public Guid StudyRoomId { get; set; }

        public DateOnly ReservationDate { get; set; }

        public TimeSpan StartTime { get; set; }
    }
}
