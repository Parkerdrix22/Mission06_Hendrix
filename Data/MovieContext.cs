using Microsoft.EntityFrameworkCore;
using Mission06_Hendrix.Models;

namespace Mission06_Hendrix.Data
{
    // Database context class used by Entity Framework Core
    // This connects the application to the SQLite database
    public class MovieContext : DbContext
    {
        // Constructor receives database options from Program.cs
        public MovieContext(DbContextOptions<MovieContext> options) : base(options) { }

        // Represents the Movies table in the database
        public DbSet<Movie> Movies => Set<Movie>();

        // Seeds the database with initial movies (adds them automatically during migration)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    MovieId = 1001,
                    Category = "Action",
                    Title = "The Dark Knight",
                    Year = 2008,
                    Director = "Christopher Nolan",
                    Rating = Rating.PG13,
                    Edited = false,
                    LentTo = null,
                    Notes = "Classic"
                },
                new Movie
                {
                    MovieId = 1002,
                    Category = "Sci-Fi",
                    Title = "Interstellar",
                    Year = 2014,
                    Director = "Christopher Nolan",
                    Rating = Rating.PG13,
                    Edited = false,
                    LentTo = null,
                    Notes = "Amazing"
                },
                new Movie
                {
                    MovieId = 1003,
                    Category = "Animation",
                    Title = "Spider-Verse",
                    Year = 2018,
                    Director = "Bob Persichetti",
                    Rating = Rating.PG,
                    Edited = false,
                    LentTo = null,
                    Notes = "So good"
                }
            );
        }
    }
}


