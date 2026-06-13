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
    public class LanguageConfiguration : IEntityTypeConfiguration<Language>
    {
        public void Configure(EntityTypeBuilder<Language> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasData(
                new Language { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Name = "English" },
                new Language { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Name = "Azerbaijani" },
                new Language { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), Name = "French" },
                new Language { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Name = "Russian" },
                new Language { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Japanese" }
            );
        }
    }
}
