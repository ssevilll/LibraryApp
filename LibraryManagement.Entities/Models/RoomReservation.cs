namespace LibraryManagement.DataAccess.Models
{
    public class RoomReservation : AuditableEntity
    {
        public Guid StudyRoomId { get; set; }
        public string UserId { get; set; } = null!;

        public DateOnly ReservationDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public string Status { get; set; } = "Pending";

        public StudyRoom StudyRoom { get; set; } = null!;
        public AppUser User { get; set; } = null!;
    }
}
