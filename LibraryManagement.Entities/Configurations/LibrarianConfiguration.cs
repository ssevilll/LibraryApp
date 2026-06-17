using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class LibrarianConfiguration : IEntityTypeConfiguration<Librarian>
    {
        public void Configure(EntityTypeBuilder<Librarian> builder)
        {
            builder.Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.PhoneNumber)
                .IsRequired()
                .HasMaxLength(15);

            builder.Property(l => l.IsBlocked)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(l => l.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            //todo: Add seed data for Librarian
            //builder.HasData(
            //    new Librarian
            //    {
            //        Id = Guid.NewGuid(),
            //        Name = "Librarian 1",
            //        Email = "librarian@example.com",
            //        PhoneNumber = "1234567890",
            //        IsBlocked = false,
            //        IsActive = true
            //    }
            //);
        }
    }
}
