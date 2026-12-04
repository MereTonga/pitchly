using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pitchly.Api.Contracts.Districts;
using Pitchly.Api.Data;

namespace Pitchly.Api.Controllers;

[ApiController]
[Route("api/districts")]
public class DistrictsController(PitchlyDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DistrictResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var districts = await db.Districts
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .Select(d => new DistrictResponse(d.Id, d.Name))
            .ToListAsync(cancellationToken);

        return Ok(districts);
    }
}