namespace LibraryManagement.DataAccess.Models
{
    public class RoomAmenities : BaseEntity
    {
        public Guid RoomId { get; set; }
        public StudyRoom Room { get; set; } = null!;
        public Guid AmenityId { get; set; }
        public Amenity Amenity { get; set; } = null!;
    }
}
