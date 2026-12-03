namespace Pitchly.Api.Entities;

public class Payment
{
    public Guid Id { get; set; }

    public Guid ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;

    public PaymentType Type { get; set; }
    public PaymentStatus Status { get; set; }
    public decimal Amount { get; set; }

    public required string Provider { get; set; }
    public string? ProviderReference { get; set; }

    public DateTime CreatedAt { get; set; }
}