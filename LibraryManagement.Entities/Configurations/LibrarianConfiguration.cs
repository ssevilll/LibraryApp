using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class LibrarianConfiguration : IEntityTypeConfiguration<Librarian>
    {
        public void Configure(EntityTypeBuilder<Librarian> builder)
        {
            builder.Property(l => l.Salary)
                .HasColumnType("decimal(18,2)");

            builder.Property(l => l.IsBlocked)
                .HasDefaultValue(false);

            builder.Property(l => l.IsActive)
                .HasDefaultValue(true);

            builder.HasOne(l => l.User)
                .WithOne()
                .HasForeignKey<Librarian>(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(l => l.Library)
                .WithMany(lib => lib.Librarians)
                .HasForeignKey(l => l.LibraryId);

            builder.HasData(
                new Librarian
                {
                    Id = Guid.Parse("aaaaaaaa-1111-1111-1111-111111111111"),
                    UserId = "22222222-2222-2222-2222-222222222222",
                    Salary = 1200,
                    LibraryId = Guid.Parse("10101010-1010-1010-1010-101010101010"),
                    IsActive = true,
                    IsBlocked = false
                }
            );
        }

    }
}
