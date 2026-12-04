using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Repositories;
public class RentalService : IRentalService
{
    private readonly IGenericRepository<Rental, RentalDbContext> _rentalRepository;
    private readonly IMovieRepository _movieRepository;

    public RentalService(
        IGenericRepository<Rental, RentalDbContext> rentalRepository,
        IMovieRepository movieRepository)
    {
        _rentalRepository = rentalRepository;
        _movieRepository = movieRepository;
    }
    public async Task<List<RentalHistoryVm>> GetRentalHistoryAsync(int customerId)
    {
        // 1. Récupérer les locations du client
        var rentals = await _rentalRepository.Query()
            .Where(r => r.CustomerId == customerId)
            .ToListAsync();

        // Si le client n'a aucune location
        if (!rentals.Any())
            return new List<RentalHistoryVm>();

        // 2. Récupérer les identifiants des films concernés
        var movieIds = rentals
            .Select(r => r.MovieId)
            .Distinct()
            .ToList();

        // 3. Récupérer tous les films en une seule requête
        var movies = await _movieRepository.Query()
            .Where(m => movieIds.Contains(m.Id))
            .ToListAsync();

        // 4. Associer chaque location à son film
        var result = rentals.Join(
            movies,
            rental => rental.MovieId,
            movie => movie.Id,
            (rental, movie) => new RentalHistoryVm
            {
                MovieName = movie.Name,
                RentedAt = rental.RentedAt
            }
        ).ToList();

        return result;
    }
}