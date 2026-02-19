using Microsoft.EntityFrameworkCore;

namespace Mission06_GetToKnowJoel.Models;

// The DbContext is the bridge between your C# code and the SQLite database.
// It manages the connection, tracks changes to objects, and translates LINQ queries into SQL.
// Each DbSet represents a table in the database that you can query and modify.
public class MovieDbContext : DbContext
{
    // Constructor — receives connection options (like the database file path) from Program.cs
    public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options) { }

    // DbSet<Movie> maps to the "Movies" table — use _context.Movies to query/add/update/delete movies
    public DbSet<Movie> Movies => Set<Movie>();

    // DbSet<Category> maps to the "Categories" table — used for the category dropdown in forms
    public DbSet<Category> Categories => Set<Category>();
}