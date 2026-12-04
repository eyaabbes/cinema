
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Data;

namespace ASPCoreFirstApp.Repositories
{
    public interface IMovieRepository
        : IGenericRepository<Movie, ApplicationDbContext>
    {
        Task<List<Movie>> GetByGenreAsync(int genreId);

        Task<List<Movie>> GetAvailableAsync();
        Task<List<Movie>> GetAllWithGenreAsync();
    }
}
