using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.DataAccess.Configurations
{
    public class IdentityRoleConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                new IdentityRole
                {
                    Id = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
                    Name = "ADMIN",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Id = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
                    Name = "MEMBER",
                    NormalizedName = "MEMBER"
                },
                new IdentityRole
                {
                    Id = "cccccccc-cccc-cccc-cccc-cccccccccccc",
                    Name = "LIBRARIAN",
                    NormalizedName = "LIBRARIAN"
                }
            );
        }
    }
}