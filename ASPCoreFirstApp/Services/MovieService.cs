
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Data;
namespace ASPCoreFirstApp.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IGenericRepository<Genre, ApplicationDbContext>
    _genreRepository;
        private readonly IGenericRepository<Rental, RentalDbContext>
        _rentalRepository;
        private readonly IGenericRepository<Customer, RentalDbContext> _customerRepository;

        public MovieService(IMovieRepository movieRepository, IGenericRepository<Genre, ApplicationDbContext> genreRepository, IGenericRepository<Rental, RentalDbContext> rentalRepository, IGenericRepository<Customer, RentalDbContext> customerRepository)
        {
            _movieRepository = movieRepository;
            _genreRepository = genreRepository;
            _rentalRepository = rentalRepository;
            _customerRepository = customerRepository;
        }

        // 1. Lister les films d'un genre choisi
        public async Task<List<Movie>> GetMoviesByGenreAsync(int genreId)
        {
            return await _movieRepository.GetByGenreAsync(genreId);
        }

        // 2. Trier par nom puis par genre
        public async Task<List<Movie>> GetAllOrderedAsync()
        {
            var movies = await _movieRepository.GetAllWithGenreAsync();

            return movies
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Genre!.Name)
                .ToList();
        }

        // 3. Récupérer les films par GenreId
        public async Task<List<Movie>> GetMoviesByGenreIdAsync(int genreId)
        {
            return await _movieRepository.GetByGenreAsync(genreId);
        }

        // 4. Films disponibles d'un genre avec tri et pagination
        public async Task<List<Movie>> GetAvailableMoviesByGenreAsync(
            int genreId,
            int page,
            int pageSize)
        {
            if (page < 1)
                page = 1;

            if (pageSize < 1)
                pageSize = 5;

            var movies = await _movieRepository.GetAvailableAsync();

            return movies
                .Where(m => m.GenreId == genreId)
                .OrderBy(m => m.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
        public async Task<List<MovieListItemVm>> GetMovieListAsync()
        {
            return await _movieRepository.Query()
                .Select(m => new MovieListItemVm
                {
                    Name = m.Name,
                    GenreName = m.Genre!.Name,
                    IsAvailable = m.IsAvailable
                })
                .ToListAsync();
        }
        public async Task<List<GenreMovieCountVm>> GetMovieCountByGenreAsync()
        {
            return await _genreRepository.Query()
                .GroupJoin(
                    _movieRepository.Query(),
                    genre => genre.Id,
                    movie => movie.GenreId,
                    (genre, movies) => new GenreMovieCountVm
                    {
                        GenreName = genre.Name,
                        MovieCount = movies.Count()
                    })
                .OrderByDescending(g => g.MovieCount)
                .ToListAsync();
        }
        public async Task<List<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable)
        {
            var query = _movieRepository.Query();

            // Filtrer par mot-clé
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();

                query = query.Where(m =>
                    m.Name.ToLower().Contains(keyword));
            }

            // Filtrer par genre
            if (genreId.HasValue)
            {
                query = query.Where(m =>
                    m.GenreId == genreId.Value);
            }

            // Filtrer les films disponibles
            if (onlyAvailable)
            {
                query = query.Where(m => m.IsAvailable);
            }

            return await query.ToListAsync();
        }
        public async Task<bool> CanDeleteGenreAsync(int genreId)
        {
            // Vérifier que le genre existe
            bool genreExists = await _genreRepository
                .Query()
                .AnyAsync(g => g.Id == genreId);

            if (!genreExists)
                return false;

            // Vérifier qu'aucun film n'utilise ce genre
            bool noMovies = await _movieRepository
                .Query()
                .AllAsync(m => m.GenreId != genreId);

            return noMovies;
        }
        public async Task<List<Rental>> GetLastRentalsAsync(
    int customerId, int n)
        {
            if (n <= 0)
                return new List<Rental>();

            return await _rentalRepository.Query()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .Take(n)
                .ToListAsync();
        }
        public async Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top)
        {
            if (top <= 0)
                return new List<MostRentedMovieVm>();

            // 1. Regrouper les locations par MovieId
            var rentalCounts = await _rentalRepository.Query()
                .GroupBy(r => r.MovieId)
                .Select(g => new
                {
                    MovieId = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToListAsync();

            // 2. Récupérer les films correspondants dans CatalogDbContext
            var movieIds = rentalCounts.Select(x => x.MovieId).ToList();

            var movies = await _movieRepository.Query()
                .Where(m => movieIds.Contains(m.Id))
                .ToListAsync();

            // 3. Associer les titres aux nombres de locations
            return rentalCounts
                .Join(
                    movies,
                    count => count.MovieId,
                    movie => movie.Id,
                    (count, movie) => new MostRentedMovieVm
                    {
                        MovieName = movie.Name,
                        RentalCount = count.Count
                    })
                .ToList();
        }
        public async Task<List<Movie>> GetNeverRentedMoviesAsync()
        {
            // Récupérer les identifiants des films déjà loués
            var rentedMovieIds = await _rentalRepository.Query()
                .Select(r => r.MovieId)
                .Distinct()
                .ToListAsync();

            // Récupérer les films dont l'identifiant n'existe pas
            // dans la liste des films loués
            return await _movieRepository.Query()
                .Where(m => !rentedMovieIds.Contains(m.Id))
                .ToListAsync();
        }
        public async Task<double> GetAverageRentalsPerCustomerAsync()
        {
            var counts = await _customerRepository.Query()
                .GroupJoin(
                    _rentalRepository.Query(),
                    customer => customer.Id,
                    rental => rental.CustomerId,
                    (customer, rentals) => rentals.Count()
                )
                .ToListAsync();

            if (!counts.Any())
                return 0;

            return counts.Average();
        }
    }
}
