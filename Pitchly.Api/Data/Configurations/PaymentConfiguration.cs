using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pitchly.Api.Entities;

namespace Pitchly.Api.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(p => p.Amount).HasPrecision(10, 2);
        builder.Property(p => p.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.Provider).HasMaxLength(30);
        builder.Property(p => p.ProviderReference).HasMaxLength(100);
        builder.HasOne(p => p.Reservation)
            .WithMany()
            .HasForeignKey(p => p.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.Provider, p.ProviderReference }).IsUnique();

        builder.ToTable(t => t.HasCheckConstraint("ck_payments_amount", "amount > 0"));
    }
}
