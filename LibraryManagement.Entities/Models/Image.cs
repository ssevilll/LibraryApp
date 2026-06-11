using LibraryManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.DataAccess.Models
{
    public class Image: BaseEntity
    {
        public string Url { get; set; } = null!;
        public Guid BookId { get; set; }
        public Book Book { get; set; } = null!;
    }
}
