using LibraryManagement.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Entities.Models
{
    public class Book : AuditableEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime PublishedDate { get; set; }
        public string MainImageUrl { get; set; } = null!;
        public int PageCount { get; set; }
        public decimal Price { get; set; }
        public int DiscountPercentage { get; set; }
        public decimal Rating { get; set; }
        public bool IsNew { get; set; }
        public bool InStock { get; set; }
        public Guid AuthorId { get; set; }
        public Author Author { get; set; } = new Author();
        public List<Image> AdditionalImages { get; set; } = new List<Image>();
        public List<Genre> Genres { get; set; } = new List<Genre>();
        public Guid LibraryId { get; set; }
        public Library Library { get; set; } = new Library();

    }
}
