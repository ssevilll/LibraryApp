using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class AmenityConfiguration : IEntityTypeConfiguration<Amenity>
    {
        public void Configure(EntityTypeBuilder<Amenity> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.HasData(
                 new Amenity{ Id = Guid.Parse("aaaaaaaa-1111-1111-1111-111111111111"),  Name = "Wi-Fi" },
                 new Amenity{ Id = Guid.Parse("bbbbbbbb-2222-2222-2222-222222222222"), Name = "TV" },
                 new Amenity{ Id = Guid.Parse("cccccccc-3333-3333-3333-333333333333"), Name = "WhiteBoard" },
                 new Amenity{ Id = Guid.Parse("dddddddd-4444-4444-4444-444444444444"), Name = "Conditioner" },
                 new Amenity{ Id = Guid.Parse("eeeeeeee-5555-5555-5555-555555555555"), Name = "Recording" }
            );
        }
    }
}