
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IReviewRepository
{
    // Récupérer tous les avis
    Task<List<Review>> GetAllAsync();

    // Récupérer les avis d'un film
    Task<List<Review>> GetByMovieIdAsync(int movieId);

    // Ajouter un avis
    Task CreateAsync(Review review);
}
