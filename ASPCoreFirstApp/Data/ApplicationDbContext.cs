using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models;
using System.Text.Json;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies => Set<Movie>();

        public DbSet<Genre> Genres => Set<Genre>();
        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            // 1. Lire le fichier JSON
            var path = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "Seed",
                "genres.json"
            );

            // 2. Convertir le JSON en liste de Genre
            var genres = JsonSerializer.Deserialize<List<Genre>>(
                File.ReadAllText(path),
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            ) ?? new List<Genre>();

            // 3. Ajouter les genres
            mb.Entity<Genre>().HasData(genres);

            // 4. Ajouter les films
            mb.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 3,
                    Name = "Inception",
                    GenreId = 3,
                    IsAvailable = true
                },
                new Movie
                {
                    Id = 4,
                    Name = "Gladiator",
                    GenreId = 1,
                    IsAvailable = true
                },
                new Movie
                {
                    Id = 5,
                    Name = "Interstellar",
                    GenreId = 3,
                    IsAvailable = true
                }
            );
        }
    }
}