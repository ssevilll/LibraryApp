using LibraryManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class ImageConfiguration : IEntityTypeConfiguration<Image>
    {
        public void Configure(EntityTypeBuilder<Image> builder)
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Url)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasData(
                new Image { Id = Guid.NewGuid(), Url = "/images/foundation_back.jpg", BookId = Guid.Parse("b1b1b1b1-b1b1-b1b1-b1b1-b1b1b1b1b1b1") },
                new Image { Id = Guid.NewGuid(), Url = "/images/hp1_back.jpg", BookId = Guid.Parse("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2") },
                new Image { Id = Guid.NewGuid(), Url = "/images/orient_express_back.jpg", BookId = Guid.Parse("b3b3b3b3-b3b3-b3b3-b3b3-b3b3b3b3b3b3") },
                new Image { Id = Guid.NewGuid(), Url = "/images/history_of_time_back.jpg", BookId = Guid.Parse("b4b4b4b4-b4b4-b4b4-b4b4-b4b4b4b4b4b4") },
                new Image { Id = Guid.NewGuid(), Url = "/images/steve_jobs_back.jpg", BookId = Guid.Parse("b5b5b5b5-b5b5-b5b5-b5b5-b5b5b5b5b5b5") }
            );
        }
    }
}
