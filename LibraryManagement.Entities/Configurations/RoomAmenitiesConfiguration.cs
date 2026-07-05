using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class RoomAmenitiesConfiguration : IEntityTypeConfiguration<RoomAmenities>
    {
        public void Configure(EntityTypeBuilder<RoomAmenities> builder)
        {
            builder.HasKey(ra => new { ra.RoomId, ra.AmenityId });
        }

    }
}
