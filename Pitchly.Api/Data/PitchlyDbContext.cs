using Microsoft.EntityFrameworkCore;

namespace Pitchly.Api.Data;

public class PitchlyDbContext(DbContextOptions<PitchlyDbContext> options) : DbContext(options)
{
}