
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
        }
    }
}
