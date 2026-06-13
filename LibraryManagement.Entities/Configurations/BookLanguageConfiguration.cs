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
    public class BookLanguageConfiguration : IEntityTypeConfiguration<BookLanguage>
    {
        public void Configure(EntityTypeBuilder<BookLanguage> builder)
        {
            builder.HasKey(bl => new { bl.BookId, bl.LanguageId });

            builder.HasData(
                new BookLanguage { Id = Guid.NewGuid(), BookId = Guid.Parse("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), LanguageId = Guid.Parse("66666666-6666-6666-6666-666666666666") }, // Foundation - English
                new BookLanguage { Id = Guid.NewGuid(), BookId = Guid.Parse("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), LanguageId = Guid.Parse("66666666-6666-6666-6666-666666666666") }, // Harry Potter - English
                new BookLanguage { Id = Guid.NewGuid(), BookId = Guid.Parse("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), LanguageId = Guid.Parse("88888888-8888-8888-8888-888888888888") }, // Murder on Orient - French
                new BookLanguage { Id = Guid.NewGuid(), BookId = Guid.Parse("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), LanguageId = Guid.Parse("66666666-6666-6666-6666-666666666666") }, // History of Time - English
                new BookLanguage { Id = Guid.NewGuid(), BookId = Guid.Parse("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), LanguageId = Guid.Parse("66666666-6666-6666-6666-666666666666") }  // Steve Jobs - English
            );
        }
    }
}
