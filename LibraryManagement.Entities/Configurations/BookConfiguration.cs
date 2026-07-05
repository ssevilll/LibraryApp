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

            builder.HasData(
                new Book { 
                    Id = Guid.Parse("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1"), 
                    Title = "Foundation", 
                    Description = "A science fiction novel by Isaac Asimov", 
                    PublishedDate = new DateTime(1951, 5, 1), 
                    MainImageUrl = "foundation.jpg", 
                    PageCount = 255, 
                    Rating = 4.8m, 
                    IsNew = false, 
                    InStock = true, 
                    AuthorId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 
                    LibraryId = Guid.Parse("10101010-1010-1010-1010-101010101010"), 
                    CreatedAt = DateTime.UtcNow, 
                    UpdatedAt = DateTime.UtcNow 
                },
                new Book { 
                    Id = Guid.Parse("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), 
                    Title = "Harry Potter and the Sorcerer's Stone", 
                    Description = "A fantasy novel by J.K. Rowling", 
                    PublishedDate = new DateTime(1997, 6, 26), 
                    MainImageUrl = "hp1.jpg", 
                    PageCount = 309, 
                    Rating = 4.9m, 
                    IsNew = false, 
                    InStock = true, 
                    AuthorId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), 
                    LibraryId = Guid.Parse("20202020-2020-2020-2020-202020202020"), 
                    CreatedAt = DateTime.UtcNow, 
                    UpdatedAt = DateTime.UtcNow 
                },
                new Book { 
                    Id = Guid.Parse("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3"), 
                    Title = "Murder on the Orient Express", 
                    Description = "A detective novel by Agatha Christie", 
                    PublishedDate = new DateTime(1934, 1, 1), 
                    MainImageUrl = "orient_express.jpg", 
                    PageCount = 256, 
                    Rating = 4.7m, 
                    IsNew = false, 
                    InStock = true, 
                    AuthorId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"), 
                    LibraryId = Guid.Parse("30303030-3030-3030-3030-303030303030"), 
                    CreatedAt = DateTime.UtcNow, 
                    UpdatedAt = DateTime.UtcNow 
                },
                new Book { 
                    Id = Guid.Parse("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4"), 
                    Title = "A Brief History of Time", 
                    Description = "A popular-science book on cosmology by Stephen Hawking", 
                    PublishedDate = new DateTime(1988, 3, 1), 
                    MainImageUrl = "history_of_time.jpg", 
                    PageCount = 212, 
                    Rating = 4.6m, 
                    IsNew = false, 
                    InStock = true, 
                    AuthorId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), 
                    LibraryId = Guid.Parse("40404040-4040-4040-4040-404040404040"), 
                    CreatedAt = DateTime.UtcNow, 
                    UpdatedAt = DateTime.UtcNow 
                },
                new Book { 
                    Id = Guid.Parse("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5"), 
                    Title = "Steve Jobs", 
                    Description = "The authorized self-titled biography of Steve Jobs", 
                    PublishedDate = new DateTime(2011, 10, 24), 
                    MainImageUrl = "steve_jobs.jpg", 
                    PageCount = 656, 
                    Rating = 4.6m, 
                    IsNew = true, 
                    InStock = true, 
                    AuthorId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"), 
                    LibraryId = Guid.Parse("50505050-5050-5050-5050-505050505050"), 
                    CreatedAt = DateTime.UtcNow, 
                    UpdatedAt = DateTime.UtcNow 
                }
            );
        }
    }
}
