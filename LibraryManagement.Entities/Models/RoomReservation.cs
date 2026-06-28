namespace LibraryManagement.DataAccess.Models
{
    public class RoomReservation : AuditableEntity
    {
        public Guid StudyRoomId { get; set; }
        public string UserId { get; set; } = null!;
        public DateTime ReservationDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        //todo: extract status to enum
        public string Status { get; set; } = "Pending"; // e.g., Pending, Confirmed, Cancelled
        public StudyRoom StudyRoom { get; set; } = null!;
        public AppUser User { get; set; } = null!;
    }
}
