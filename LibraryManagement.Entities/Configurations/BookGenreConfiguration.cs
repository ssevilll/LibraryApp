using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.DataAccess.Configurations
{
    public class BookGenreConfiguration : IEntityTypeConfiguration<BookGenre>
    {
        void IEntityTypeConfiguration<BookGenre>.Configure(EntityTypeBuilder<BookGenre> builder)
        {
            builder.HasKey(bg => new { bg.BookId, bg.GenreId });

            builder.HasData(
                new BookGenre { BookId = Guid.Parse("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), GenreId = Guid.Parse("11111111-1111-1111-1111-111111111111") }, // Foundation - SciFi
                new BookGenre { BookId = Guid.Parse("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), GenreId = Guid.Parse("22222222-2222-2222-2222-222222222222") }, // Harry Potter - Fantasy
                new BookGenre { BookId = Guid.Parse("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), GenreId = Guid.Parse("33333333-3333-3333-3333-333333333333") }, // Murder on Orient - Mystery
                new BookGenre { BookId = Guid.Parse("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), GenreId = Guid.Parse("44444444-4444-4444-4444-444444444444") }, // History of Time - Non-Fiction
                new BookGenre { BookId = Guid.Parse("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), GenreId = Guid.Parse("55555555-5555-5555-5555-555555555555") }  // Steve Jobs - Biography
            );
        }
    }
}
