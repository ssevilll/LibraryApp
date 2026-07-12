namespace LibraryManagement.Presentation.ViewModels
{
    public class AnnouncementViewModel
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public DateTime AnnounceDate { get; set; }

        public string Publisher { get; set; } = string.Empty;

        public bool IsImportant { get; set; }
    }
}
