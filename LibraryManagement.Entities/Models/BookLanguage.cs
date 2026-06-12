using LibraryManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.DataAccess.Models
{
    public class BookLanguage : BaseEntity
    {
        public Guid BookId { get; set; }
        public Book Book { get; set; } = null!;
        public Guid LanguageId { get; set; }
        public Language Language { get; set; } = null!;
    }
}
