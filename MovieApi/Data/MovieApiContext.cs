using Microsoft.EntityFrameworkCore;

public class MovieApiContext(DbContextOptions<MovieApiContext> options) : DbContext(options)
{
    public DbSet<MovieApi.Models.Movie> Movie { get; set; } = default!;
    public DbSet<MovieApi.Models.Actor> Actor { get; set; } = default!;
    public DbSet<MovieApi.Models.Review> Review { get; set; } = default!;
    public DbSet<MovieApi.Models.Genre> Genre { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MovieApi.Models.Genre>().HasData(
            new MovieApi.Models.Genre { Id = 1, Name = "Drama" },
            new MovieApi.Models.Genre { Id = 2, Name = "Crime" },
            new MovieApi.Models.Genre { Id = 3, Name = "Action" },
            new MovieApi.Models.Genre { Id = 4, Name = "Sci-Fi" },
            new MovieApi.Models.Genre { Id = 5, Name = "Thriller" },
            new MovieApi.Models.Genre { Id = 6, Name = "Comedy" },
            new MovieApi.Models.Genre { Id = 7, Name = "Adventure" }
        );
    }
}
