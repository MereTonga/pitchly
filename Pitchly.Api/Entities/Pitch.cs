namespace Pitchly.Api.Entities;

public class Pitch
{
    public Guid Id { get; set; }

    public required string Name { get; set; }
    public bool IsIndoor { get; set; }
    public int PlayersPerSide { get; set; }

    public decimal HourlyPrice { get; set; }
    public TimeOnly OpenTime { get; set; }
    public TimeOnly CloseTime { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public Guid FacilityId { get; set; }
    public Facility Facility { get; set; } = null!;
}