namespace LibraryManagement.Business.DTOs.ReservationDTOs
{
    public class ReservationReturnDto
    {
        public Guid Id { get; set; }
        public string RoomName { get; set; }
        public string LibraryName { get; set; }
        public string UserName { get; set; }
        public DateOnly ReservationDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
