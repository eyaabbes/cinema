
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Services
{
    public interface IMovieService
    {
        // 1. Films d'un genre choisi
        Task<List<Movie>> GetMoviesByGenreAsync(int genreId);

        // 2. Films triés par nom puis par genre
        Task<List<Movie>> GetAllOrderedAsync();

        // 3. Films par GenreId
        Task<List<Movie>> GetMoviesByGenreIdAsync(int genreId);

        // 4. Films disponibles avec tri et pagination
        Task<List<Movie>> GetAvailableMoviesByGenreAsync(
            int genreId,
            int page,
            int pageSize);
        Task<List<MovieListItemVm>> GetMovieListAsync();
        Task<List<GenreMovieCountVm>> GetMovieCountByGenreAsync();
        Task<List<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable);
        Task<bool> CanDeleteGenreAsync(int genreId);
        Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
        Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top);
        Task<List<Movie>> GetNeverRentedMoviesAsync();
        Task<double> GetAverageRentalsPerCustomerAsync();
    }
}
