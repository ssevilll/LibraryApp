using Microsoft.AspNetCore.Http;

namespace LibraryManagement.Business.DTOs.BookDTOs
{
    public class BookUpdateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime PublishedDate { get; set; }
        public int PageCount { get; set; }
        public decimal Rating { get; set; }
        public bool IsNew { get; set; }
        public bool InStock { get; set; }

        public Guid AuthorId { get; set; }
        public Guid LibraryId { get; set; }

        public List<Guid> GenreIds { get; set; } = [];
        public List<Guid> LanguageIds { get; set; } = [];

        public IFormFile? MainImage { get; set; }

        public List<IFormFile>? AdditionalImages { get; set; }
    }
}
