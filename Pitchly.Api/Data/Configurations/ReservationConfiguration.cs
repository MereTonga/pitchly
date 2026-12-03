using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pitchly.Api.Entities;

namespace Pitchly.Api.Data.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.Property(r => r.TotalPrice).HasPrecision(10, 2);
        builder.Property(r => r.DepositAmount).HasPrecision(10, 2);

        builder.HasOne(r => r.Pitch)
            .WithMany()
            .HasForeignKey(r => r.PitchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.CancelledBy).HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.CancellationReason).HasMaxLength(500);

        builder.HasIndex(r => new { r.PitchId, r.StartsAt });
        builder.HasIndex(r => new { r.UserId, r.StartsAt });

        builder.HasIndex(r => r.UserId)
            .IsUnique()
            .HasFilter("status = 'PendingPayment'")
            .HasDatabaseName("ux_reservations_user_pending_hold");

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("ck_reservations_time_range", "ends_at > starts_at");
            t.HasCheckConstraint("ck_reservations_prices",
                "total_price >= 0 AND deposit_amount >= 0 AND deposit_amount <= total_price");
            t.HasCheckConstraint("ck_reservations_pending_has_hold",
                "status <> 'PendingPayment' OR hold_expires_at IS NOT NULL");
            t.HasCheckConstraint("ck_reservations_cancelled_has_details",
                "status <> 'Cancelled' OR (cancelled_at IS NOT NULL AND cancelled_by IS NOT NULL)");
        });
    }
}
