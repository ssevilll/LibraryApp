using LibraryManagement.DataAccess.Models;

namespace LibraryManagement.Business.DTOs.BookDTOs
{
    public class BookReturnDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime PublishedDate { get; set; }
        public string MainImageUrl { get; set; } = null!;
        public int PageCount { get; set; }
        public decimal Rating { get; set; }
        public bool IsNew { get; set; }
        public bool InStock { get; set; }

        public string AuthorName { get; set; } = null!;
        public string LibraryName { get; set; } = null!;

        public List<string> Genres { get; set; } = new();
        public List<string> AdditionalImages { get; set; } = new();

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
