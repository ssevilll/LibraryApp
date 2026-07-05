using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class StudyRoomConfiguration : IEntityTypeConfiguration<StudyRoom>
    {
        public void Configure(EntityTypeBuilder<StudyRoom> builder)
        {
            builder.Property(sr => sr.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(sr => sr.Capacity)
                .IsRequired();
            builder.Property(sr => sr.IsAvailable)
                .IsRequired()
                .HasDefaultValue(true);
            builder.Property(sr => sr.LibraryId)
                .IsRequired();
            builder.HasOne(sr => sr.Library)
                .WithMany(l => l.StudyRooms)
                .HasForeignKey(sr => sr.LibraryId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasKey(sr => sr.Id);
            builder.HasMany(sr => sr.RoomReservations)
                .WithOne(rr => rr.StudyRoom)
                .HasForeignKey(rr => rr.StudyRoomId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(r => r.RoomAmenities)
               .WithOne(ra => ra.Room)
               .HasForeignKey(ra => ra.RoomId);
        }
    }
}
