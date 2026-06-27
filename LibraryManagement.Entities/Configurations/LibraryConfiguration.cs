using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class LibraryConfiguration : IEntityTypeConfiguration<Library>
    {
        public void Configure(EntityTypeBuilder<Library> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(l => l.Location)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(l => l.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);
            builder.Property(l => l.Email)
                .IsRequired()
                .HasMaxLength(100);
             builder.HasMany(l => l.Books)
                .WithOne(b => b.Library)
                .HasForeignKey(b => b.LibraryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(l => l.StudyRooms)
                .WithOne(sr => sr.Library)
                .HasForeignKey(sr => sr.LibraryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Library { Id = Guid.Parse("10101010-1010-1010-1010-101010101010"), Name = "Central Library", Location = "Downtown", PhoneNumber = "555-0101", Email = "central@library.com" },
                new Library { Id = Guid.Parse("20202020-2020-2020-2020-202020202020"), Name = "North Branch", Location = "Northside", PhoneNumber = "555-0202", Email = "north@library.com" },
                new Library { Id = Guid.Parse("30303030-3030-3030-3030-303030303030"), Name = "South Branch", Location = "Southside", PhoneNumber = "555-0303", Email = "south@library.com" },
                new Library { Id = Guid.Parse("40404040-4040-4040-4040-404040404040"), Name = "East Branch", Location = "Eastside", PhoneNumber = "555-0404", Email = "east@library.com" },
                new Library { Id = Guid.Parse("50505050-5050-5050-5050-505050505050"), Name = "West Branch", Location = "Westside", PhoneNumber = "555-0505", Email = "west@library.com" }
            );
        }
    }
}
