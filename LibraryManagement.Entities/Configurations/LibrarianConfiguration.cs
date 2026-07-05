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
        }
    }
}
