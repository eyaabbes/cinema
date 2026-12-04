
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Repositories
{
    public class MovieRepository
        : GenericRepository<Movie, ApplicationDbContext>,
          IMovieRepository
    {
        public MovieRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<List<Movie>> GetByGenreAsync(int genreId)
        {
            return await _dbSet
                .Where(m => m.GenreId == genreId)
                .ToListAsync();
        }

        public async Task<List<Movie>> GetAvailableAsync()
        {
            return await _dbSet
                .Where(m => m.IsAvailable)
                .Include(m => m.Genre)
                .ToListAsync();
        }


        public async Task<List<Movie>> GetAllWithGenreAsync()
        {
            return await _dbSet
                .Include(m => m.Genre)
                .ToListAsync();
        }
    }
}
