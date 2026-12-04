using MongoDB.Driver;
using Microsoft.Extensions.Options;

public class ReviewService
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewService(IOptions<MongoDbSettings> settings)
    {
        var mongoClient = new MongoClient(
            settings.Value.ConnectionString);

        var database = mongoClient.GetDatabase(
            settings.Value.DatabaseName);

        _reviews = database.GetCollection<Review>("reviews");
    }

    // Calculer la moyenne des notes d'un film
    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var reviews = await GetByMovieIdAsync(movieId);

        if (!reviews.Any())
        {
            return 0;
        }

        return reviews.Average(r => r.Rating);
    }


    // Récupérer tous les avis
    public async Task<List<Review>> GetAllAsync()
    {
        return await _reviews.Find(_ => true).ToListAsync();
    }

    // Récupérer les avis d'un film
    public async Task<List<Review>> GetByMovieIdAsync(int movieId)
    {
        return await _reviews
            .Find(r => r.MovieId == movieId)
            .ToListAsync();
    }

    // Ajouter un avis
    public async Task CreateAsync(Review review)
    {
        await _reviews.InsertOneAsync(review);
    }
}