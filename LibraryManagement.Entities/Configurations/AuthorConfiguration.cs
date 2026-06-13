using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(100);
             builder.HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Author { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Isaac Asimov" },
                new Author { Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), Name = "J.K. Rowling" },
                new Author { Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"), Name = "Agatha Christie" },
                new Author { Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), Name = "Stephen Hawking" },
                new Author { Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"), Name = "Walter Isaacson" }
            );
        }
    }
}
