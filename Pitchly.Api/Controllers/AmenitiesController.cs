using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pitchly.Api.Contracts.Amenities;
using Pitchly.Api.Data;

namespace Pitchly.Api.Controllers;

[ApiController]
[Route("api/amenities")]
public class AmenitiesController(PitchlyDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AmenityResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var amenities = await db.Amenities
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .Select(a => new AmenityResponse(a.Id, a.Name))
            .ToListAsync(cancellationToken);

        return Ok(amenities);
    }
}