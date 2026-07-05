namespace LibraryManagement.DataAccess.Models
{
    public class Amenity : BaseEntity
    {
        public string Name { get; set; } = null!;
        public List<RoomAmenities> RoomAmenities { get; set; } = new();
    }
}
