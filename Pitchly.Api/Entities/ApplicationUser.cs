using Microsoft.AspNetCore.Identity;

namespace Pitchly.Api.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public required string FullName { get; set; }
    public DateTime CreatedAt { get; set; }
}