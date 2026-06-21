using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(u => u.Balance)
                .HasColumnType("decimal(18,2)");
            builder.Property(u => u.Loan)
                .HasColumnType("decimal(18,2)");
            builder.HasIndex(u => u.Email)
                .IsUnique();
            builder.Property(u => u.RefreshToken)
                .HasMaxLength(300);
            builder.Property(u => u.RefreshTokenExpiry)
                .HasColumnType("datetime2");
            builder.Property(u => u.IsSubscribed)
                .IsRequired();
        }
    }
}
