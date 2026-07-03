using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>

    {
        public void Configure(EntityTypeBuilder<Announcement> builder)
        {

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.Content)
                .IsRequired();

            builder.Property(a => a.AnnounceDate)
                .IsRequired()
                .HasColumnType("datetime");

            builder.Property(a => a.Publisher)
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}
