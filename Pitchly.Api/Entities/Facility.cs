namespace Pitchly.Api.Entities;

public class Facility
{
    public Guid Id { get; set; }

    public required string Name { get; set; }
    public required string Address { get; set; }
    public required string Phone { get; set; }
    public string? Description { get; set; }

    public decimal DepositAmount { get; set; }
    public int BookingWindowDays { get; set; } = 14;
    public int CancellationDeadlineHours { get; set; } = 24;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public Guid OwnerId { get; set; }
    public ApplicationUser Owner { get; set; } = null!;

    public int DistrictId { get; set; }
    public District District { get; set; } = null!;

    public ICollection<Amenity> Amenities { get; set; } = [];

    public ICollection<Pitch> Pitches { get; set; } = [];
}