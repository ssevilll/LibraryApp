namespace LibraryManagement.Business.DTOs.AnnouncementDTOs
{
    public class AnnouncementReturnDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime AnnounceDate { get; set; }
        public string Publisher { get; set; } = null!;
        public bool IsImportant { get; set; } = false;
    }
}
