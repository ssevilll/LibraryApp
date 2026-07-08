namespace LibraryManagement.DataAccess.Models
{
    public class Announcement : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime AnnounceDate { get; set; }
        public string Publisher { get; set; } = null!;
        public bool IsImportant { get; set; } = false;
    }
}
