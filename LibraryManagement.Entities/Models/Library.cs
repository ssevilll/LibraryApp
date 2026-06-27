using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.DataAccess.Models
{
    public class Library : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public List<Book> Books { get; set; } = new List<Book>();
        public List<Librarian> Librarians { get; set; } = new List<Librarian>();
        public List<StudyRoom> StudyRooms { get; set; } = new List<StudyRoom>();
    }
}
