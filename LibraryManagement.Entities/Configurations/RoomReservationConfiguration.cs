using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class RoomReservationConfiguration : IEntityTypeConfiguration<RoomReservation>
    {
        public void Configure(EntityTypeBuilder<RoomReservation> builder)
        {
            builder.Property(r => r.Status)
                .HasMaxLength(20)
                .IsRequired();
            builder.Property(r => r.ReservationDate)
                .HasColumnType("date")
                .IsRequired();
            builder.Property(r => r.StartTime)
                .HasColumnType("time")
                .IsRequired();
            builder.Property(r => r.EndTime)
                .HasColumnType("time")
                .IsRequired();
            builder.HasOne(r => r.StudyRoom)
                .WithMany(s => s.RoomReservations)
                .HasForeignKey(r => r.StudyRoomId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(r => r.User)
                .WithMany(u => u.RoomReservations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(r=>r.User)
                .WithMany(u=>u.RoomReservations)
                .HasForeignKey(r=>r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
