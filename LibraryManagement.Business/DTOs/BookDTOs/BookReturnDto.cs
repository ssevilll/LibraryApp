using LibraryManagement.Business.DTOs.CommentDTOs;
using LibraryManagement.DataAccess.Models;

namespace LibraryManagement.Business.DTOs.BookDTOs
{
    public class BookReturnDto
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

        public Guid AuthorId { get; set; }
        public string AuthorName { get; set; } = null!;
        public Guid LibraryId { get; set; }
        public string LibraryName { get; set; }

        public List<string> AdditionalImages { get; set; } = new List<string>();
        public List<Guid> GenreIds { get; set; } = new();
        public List<Guid> LanguageIds { get; set; } = new();

        public List<string> Genres { get; set; } = new();
        public List<string> Languages { get; set; } = new();
        public List<CommentReturnDto> Comments { get; set; } = new();
    }
}
