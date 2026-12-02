using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pitchly.Api.Entities;

namespace Pitchly.Api.Data.Configurations;

public class FacilityConfiguration : IEntityTypeConfiguration<Facility>
{
    public void Configure(EntityTypeBuilder<Facility> builder)
    {
        builder.Property(f => f.Name).HasMaxLength(100);
        builder.Property(f => f.Address).HasMaxLength(250);
        builder.Property(f => f.Phone).HasMaxLength(20);
        builder.Property(f => f.Description).HasMaxLength(1000);

        builder.Property(f => f.DepositAmount).HasPrecision(10, 2);

        builder.HasOne(f => f.Owner)
            .WithMany()
            .HasForeignKey(f => f.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.District)
            .WithMany()
            .HasForeignKey(f => f.DistrictId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(f => f.Amenities)
            .WithMany()
            .UsingEntity(
                "facility_amenities",
                r => r.HasOne(typeof(Amenity)).WithMany().HasForeignKey("AmenityId"),
                l => l.HasOne(typeof(Facility)).WithMany().HasForeignKey("FacilityId"));

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("ck_facilities_deposit_amount", "deposit_amount >= 0");
            t.HasCheckConstraint("ck_facilities_booking_window_days", "booking_window_days BETWEEN 1 AND 60");
            t.HasCheckConstraint("ck_facilities_cancellation_deadline_hours", "cancellation_deadline_hours BETWEEN 0 AND 168");
        });
    }
}