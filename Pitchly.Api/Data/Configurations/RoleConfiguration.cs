using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pitchly.Api.Auth;

namespace Pitchly.Api.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole<Guid>>
{
    public void Configure(EntityTypeBuilder<IdentityRole<Guid>> builder)
    {
        builder.HasData(
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("c51720e5-6a93-4e43-89ba-a1ac42ccff9a"),
                Name = Roles.Player,
                NormalizedName = "PLAYER",
                ConcurrencyStamp = "player-role-v1"
            },
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("a73a10d4-766b-460a-a22e-3fbd9cc14a08"),
                Name = Roles.Owner,
                NormalizedName = "OWNER",
                ConcurrencyStamp = "owner-role-v1"
            },
            new IdentityRole<Guid>
            {
                Id = Guid.Parse("879128fb-800f-4bb5-afa9-72adda241f0d"),
                Name = Roles.Admin,
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "admin-role-v1"
            });
    }
}