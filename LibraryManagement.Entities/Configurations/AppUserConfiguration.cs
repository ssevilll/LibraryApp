using LibraryManagement.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.HasKey(u=> u.Id);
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

            builder.HasMany(u => u.RoomReservations)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.Borrowings)
                .WithOne(b => b.User)
                .HasForeignKey(b => b.UserId);

            var hasher = new PasswordHasher<AppUser>();

            var admin = new AppUser
            {
                Id = "11111111-1111-1111-1111-111111111111",
                UserName = "admin@libraryapp.com",
                NormalizedUserName = "ADMIN@LIBRARYAPP.COM",
                Email = "admin@libraryapp.com",
                NormalizedEmail = "ADMIN@LIBRARYAPP.COM",
                EmailConfirmed = true,
                FullName = "Admin User",
                SecurityStamp = "ADMIN_SECURITY_STAMP"
            };

            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

            var librarian = new AppUser
            {
                Id = "22222222-2222-2222-2222-222222222222",
                UserName = "librarian1@libraryapp.com",
                NormalizedUserName = "LIBRARIAN1@LIBRARYAPP.COM",
                Email = "librarian1@libraryapp.com",
                NormalizedEmail = "LIBRARIAN1@LIBRARYAPP.COM",
                EmailConfirmed = true,
                FullName = "Librarian User",
                SecurityStamp = "LIBRARIAN_SECURITY_STAMP"
            };

            librarian.PasswordHash = hasher.HashPassword(librarian, "Librarian123!");

            builder.HasData(admin, librarian);
        }
    }
}