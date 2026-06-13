using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class GenreConfiguration : IEntityTypeConfiguration<Genre>
    {
        public void Configure(EntityTypeBuilder<Genre> builder)
        {
            builder.HasKey(g => g.Id);
            builder.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasData(
                new Genre { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Science Fiction" },
                new Genre { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Fantasy" },
                new Genre { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Mystery" },
                new Genre { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Non-Fiction" },
                new Genre { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "Biography" }
            );
        }
    }
}
