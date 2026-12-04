
using MongoDB.Driver;
using Microsoft.Extensions.Options;

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IOptions<MongoDbSettings> settings)
    {
        var mongoClient = new MongoClient(
            settings.Value.ConnectionString);

        var database = mongoClient.GetDatabase(
            settings.Value.DatabaseName);

        _reviews = database.GetCollection<Review>("reviews");
    }

    public async Task<List<Review>> GetAllAsync()
    {
        return await _reviews
            .Find(_ => true)
            .ToListAsync();
    }

    public async Task<List<Review>> GetByMovieIdAsync(int movieId)
    {
        return await _reviews
            .Find(r => r.MovieId == movieId)
            .ToListAsync();
    }

    public async Task CreateAsync(Review review)
    {
        await _reviews.InsertOneAsync(review);
    }
}
