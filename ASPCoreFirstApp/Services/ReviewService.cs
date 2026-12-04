using MongoDB.Driver;
using Microsoft.Extensions.Options;


public class ReviewService
{
    private readonly IReviewRepository _reviewRepository;

    public ReviewService(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    // Calculer la moyenne des notes d'un film
    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var reviews = await _reviewRepository.GetByMovieIdAsync(movieId);

        if (!reviews.Any())
        {
            return 0;
        }

        return reviews.Average(r => r.Rating);
    }

    // Récupérer tous les avis
    public async Task<List<Review>> GetAllAsync()
    {
        return await _reviewRepository.GetAllAsync();
    }

    // Récupérer les avis d'un film
    public async Task<List<Review>> GetByMovieIdAsync(int movieId)
    {
        return await _reviewRepository.GetByMovieIdAsync(movieId);
    }

    // Ajouter un avis
    public async Task CreateAsync(Review review)
    {
        await _reviewRepository.CreateAsync(review);
    }
}
