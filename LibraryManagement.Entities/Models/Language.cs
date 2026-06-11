using LibraryManagement.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.DataAccess.Models
{
    public class Language: BaseEntity
    {
        public string Name { get; set; } = null!;
    }
}
