using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pitchly.Api.Auth;
using Pitchly.Api.Contracts.Auth;
using Pitchly.Api.Data;
using Pitchly.Api.Entities;

namespace Pitchly.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    UserManager<ApplicationUser> userManager,
    PitchlyDbContext db) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            FullName = request.FullName,
            Email = request.Email,
            UserName = request.Email,
            CreatedAt = DateTime.UtcNow
        };

        await using var transaction = await db.Database.BeginTransactionAsync();

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return ToValidationProblem(createResult);
        }

        var role = request.IsFacilityOwner ? Roles.Owner : Roles.Player;
        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            return ToValidationProblem(roleResult);
        }

        await transaction.CommitAsync();

        return StatusCode(StatusCodes.Status201Created);
    }

    private static readonly Dictionary<string, string> IdentityErrorFields = new()
    {
        [nameof(IdentityErrorDescriber.DuplicateEmail)] = nameof(RegisterRequest.Email),
        [nameof(IdentityErrorDescriber.InvalidEmail)] = nameof(RegisterRequest.Email),
        [nameof(IdentityErrorDescriber.PasswordTooShort)] = nameof(RegisterRequest.Password)
    };

    private ActionResult ToValidationProblem(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            if (error.Code == nameof(IdentityErrorDescriber.DuplicateUserName))
            {
                continue;
            }

            var field = IdentityErrorFields.GetValueOrDefault(error.Code, string.Empty);
            ModelState.AddModelError(field, error.Description);
        }

        return ValidationProblem(ModelState);
    }
}