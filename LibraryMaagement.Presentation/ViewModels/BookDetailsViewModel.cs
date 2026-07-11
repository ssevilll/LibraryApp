namespace LibraryManagement.Presentation.ViewModels
{
        public class BookDetailsViewModel
        {
            public Guid Id { get; set; }

            public string Title { get; set; } = string.Empty;

            public string Description { get; set; } = string.Empty;

            public DateTime PublishedDate { get; set; }

            public string MainImageUrl { get; set; } = string.Empty;

            public int PageCount { get; set; }

            public double Rating { get; set; }

            public bool IsNew { get; set; }

            public bool InStock { get; set; }

            public Guid AuthorId { get; set; }

            public Guid LibraryId { get; set; }
            public string AuthorName { get; set; }
            public string LibraryName { get; set; }

            public List<string> AdditionalImages { get; set; } = [];

            public List<string> Genres { get; set; } = [];

            public List<string> Languages { get; set; } = [];

            public List<CommentViewModel> Comments { get; set; } = [];
            public List<BookViewModel> RecommendedBooks { get; set; } = [];
    }

        public class CommentViewModel
        {
            public Guid Id { get; set; }

            public string UserName { get; set; } = "";

            public string Text { get; set; } = "";

            public double Rating { get; set; }

            public DateTime CreatedAt { get; set; }
        }
    
}
