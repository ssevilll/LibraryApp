namespace LibraryManagement.DataAccess.Models
{
    public class StudyRoom : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; } = true;
        public Guid LibraryId { get; set; }
        public Library Library { get; set; } = null!;
        public List<RoomReservation> RoomReservations { get; set; } = new List<RoomReservation>();
        public List<RoomAmenities> RoomAmenities { get; set; } = new List<RoomAmenities>();

    }
}
