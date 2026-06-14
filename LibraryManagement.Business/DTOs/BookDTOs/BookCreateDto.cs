using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Business.DTOs.BookDTOs
{
    public class BookCreateDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime PublishedDate { get; set; }
        public string MainImageUrl { get; set; } = null!;
        public int PageCount { get; set; }
        public decimal Rating { get; set; }
        public bool IsNew { get; set; }
        public bool InStock { get; set; }

        public Guid AuthorId { get; set; }
        public Guid LibraryId { get; set; }

        public List<Guid> GenreIds { get; set; } = new();
        public List<string> AdditionalImageUrls { get; set; } = new();
        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
