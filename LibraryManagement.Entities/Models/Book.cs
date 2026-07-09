using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.DataAccess.Models
{
    public class Book : AuditableEntity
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
        public Author Author { get; set; } = null!;
        public List<Image> AdditionalImages { get; set; } = new List<Image>();
        public List<Genre> Genres { get; set; } = new List<Genre>();
        public List<BookLanguage> BookLanguages { get; set; } = new List<BookLanguage>();
        public List<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
        public Guid LibraryId { get; set; }
        public Library Library { get; set; } = null!;
        public List<Comment> Comments { get; set; } = new List<Comment>();
        public List<ShelfBook> ShelfBooks { get; set; } = new List<ShelfBook>();
    }
}
