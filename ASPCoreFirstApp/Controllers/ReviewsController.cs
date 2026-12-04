using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly ReviewService _reviewService;

    public ReviewsController(ReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    // GET: api/reviews
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var reviews = await _reviewService.GetAllAsync();
        return Ok(reviews);
    }

    // GET: api/reviews/movie/1
    [HttpGet("movie/{movieId}")]
    public async Task<IActionResult> GetByMovieId(int movieId)
    {
        var reviews = await _reviewService.GetByMovieIdAsync(movieId);
        return Ok(reviews);
    }

    // POST: api/reviews
    [HttpPost]
    public async Task<IActionResult> Create(Review review)
    {
        await _reviewService.CreateAsync(review);
        return Ok(review);
    }
}