using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class BorrowingConfiguration : IEntityTypeConfiguration<Borrowing>
    {
        public void Configure(EntityTypeBuilder<Borrowing> builder)
        {
            builder.HasKey(b => new { b.BookId, b.UserId });
            builder.Property(b=>b.BorrowedDate)
                .IsRequired()
                .HasColumnType("datetime2");
            builder.Property(b=>b.DueDate)
                .HasColumnType("datetime2");
            builder.Property(b=>b.ReturnedDate)
                .HasColumnType("datetime2");
            builder.Property(b => b.IsReturned)
                .IsRequired();
        }
    }
}
