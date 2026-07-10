namespace LibraryManagement.Presentation.ViewModels
{
    public class BookViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public DateTime PublishedDate { get; set; }

        public string MainImageUrl { get; set; } = null!;

        public int PageCount { get; set; }

        public decimal Rating { get; set; }

        public bool IsNew { get; set; }

        public bool InStock { get; set; }

        //public List<string> Genres { get; set; } = new();

        //public List<string> Languages { get; set; } = new();
    }
}
