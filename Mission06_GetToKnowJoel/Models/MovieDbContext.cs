using Microsoft.EntityFrameworkCore;

namespace Mission06_GetToKnowJoel.Models;

public class MovieDbContext : DbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options) { }

    public DbSet<AddMovie> Movies => Set<AddMovie>();
}