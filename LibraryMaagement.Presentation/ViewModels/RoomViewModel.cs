namespace LibraryManagement.Presentation.ViewModels
{
    public class RoomViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; }

        public Guid LibraryId { get; set; }
        public string LibraryName { get; set; } = string.Empty;

        public List<string> Amenities { get; set; } = new();
    }
}
