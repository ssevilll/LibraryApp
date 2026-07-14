using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b=> b.Id);
            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(b => b.Description)
                .IsRequired()
                .HasMaxLength(1000);
            builder.Property(b => b.PublishedDate)
                .IsRequired();
            builder.Property(b => b.MainImageUrl)
                .IsRequired()
                .HasMaxLength(500);
            builder.HasMany(b => b.AdditionalImages)
                .WithOne(i => i.Book)
                .HasForeignKey(i => i.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(b => b.Author)
                .WithMany(a=>a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(b => b.Library)
                .WithMany(l => l.Books)
                .HasForeignKey(b => b.LibraryId)
                .OnDelete(DeleteBehavior.Cascade);
             builder.Property(b => b.Rating)
                .IsRequired()
                .HasColumnType("decimal(18,2)");
             builder.Property(b => b.IsNew)
                .IsRequired();
             builder.Property(b => b.InStock)
                .IsRequired();
            builder
    .HasMany(b => b.Genres)
    .WithMany()
    .UsingEntity<BookGenre>(
        j => j
            .HasOne(bg => bg.Genre)
            .WithMany()
            .HasForeignKey(bg => bg.GenreId),

        j => j
            .HasOne(bg => bg.Book)
            .WithMany()
            .HasForeignKey(bg => bg.BookId),

        j =>
        {
            j.HasKey(bg => new { bg.BookId, bg.GenreId });
        });

        }
    }
}
