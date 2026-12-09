using System.ComponentModel.DataAnnotations;

namespace Pitchly.Api.Contracts.Auth;

public record RegisterRequest(
    [Required, MaxLength(100)] string FullName,
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required] string Password,
    bool IsFacilityOwner = false);