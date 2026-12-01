using Microsoft.EntityFrameworkCore;
using Pitchly.Api.Entities;

namespace Pitchly.Api.Data;

public class PitchlyDbContext(DbContextOptions<PitchlyDbContext> options) : DbContext(options)
{
    public DbSet<District> Districts => Set<District>();
    public DbSet<Amenity> Amenities => Set<Amenity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PitchlyDbContext).Assembly);
    }
}