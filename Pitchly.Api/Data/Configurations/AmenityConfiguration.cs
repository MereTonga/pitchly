using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pitchly.Api.Entities;

namespace Pitchly.Api.Data.Configurations;

public class AmenityConfiguration : IEntityTypeConfiguration<Amenity>
{
    public void Configure(EntityTypeBuilder<Amenity> builder)
    {
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.Name).HasMaxLength(50);
        builder.HasIndex(a => a.Name).IsUnique();

        builder.HasData(
            new Amenity { Id = 1, Name = "Duş"},
            new Amenity { Id = 2, Name = "Soyunma odası" },
            new Amenity { Id = 3, Name = "Tuvalet" },
            new Amenity { Id = 4, Name = "Otopark" },
            new Amenity { Id = 5, Name = "Krampon kiralama" },
            new Amenity { Id = 6, Name = "Kafeterya" }
        );
    }
}