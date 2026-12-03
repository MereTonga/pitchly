namespace Pitchly.Api.Entities;

public class Reservation
{
    public Guid Id { get; set; }

    public Guid PitchId { get; set; }
    public Pitch Pitch { get; set; } = null!;

    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }

    public ReservationStatus Status { get; set; }
    public DateTime? HoldExpiresAt { get; set; }

    public decimal TotalPrice { get; set; }
    public decimal DepositAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? CancelledAt { get; set; }
    public CancellationSource? CancelledBy { get; set; }
    public string? CancellationReason { get; set; }
}