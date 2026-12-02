using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pitchly.Api.Entities;

namespace Pitchly.Api.Data.Configurations;

public class PitchConfiguration : IEntityTypeConfiguration<Pitch>
{
    public void Configure(EntityTypeBuilder<Pitch> builder)
    {
        builder.Property(p => p.Name).HasMaxLength(50);
        builder.Property(p => p.HourlyPrice).HasPrecision(10, 2);
        builder.HasOne(p => p.Facility)        // p = Pitch    → "Pitch'in Facility'si"
            .WithMany(f => f.Pitches)          // f = Facility → "Facility'nin Pitches listesi"
            .HasForeignKey(p => p.FacilityId)  // p = Pitch    → "Pitch'teki FacilityId"
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.FacilityId, p.Name }).IsUnique();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("ck_pitches_players_per_side", "players_per_side BETWEEN 5 AND 11");
            t.HasCheckConstraint("ck_pitches_hourly_price", "hourly_price > 0");
            t.HasCheckConstraint("ck_pitches_open_time_full_hour",
                "EXTRACT(MINUTE FROM open_time) = 0 AND EXTRACT(SECOND FROM open_time) = 0");
            t.HasCheckConstraint("ck_pitches_close_time_full_hour",
                "EXTRACT(MINUTE FROM close_time) = 0 AND EXTRACT(SECOND FROM close_time) = 0");
            t.HasCheckConstraint("ck_pitches_open_close_differ", "open_time <> close_time");
        });
    }
}