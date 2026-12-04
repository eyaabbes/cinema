
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;
using ASPCoreFirstApp.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace ASPCoreFirstApp.Controllers
{
    [Route("Movie")]
    [Authorize(Roles = "Admin")]
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly RentalDbContext _rentalDb;
        private readonly ReviewService _reviewService;

        public MovieController(
    ApplicationDbContext db,
    ReviewService reviewService,
    RentalDbContext rentalDb)
        {
            _db = db;
            _reviewService = reviewService;
            _rentalDb = rentalDb;
        }

        [HttpGet("Index")]
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            Customer customer = new Customer
            {
                Id = 1,
                Name = "Customer 1"
            };

            // Récupération des films depuis SQL Server
            List<Movie> movies = await _db.Movies
    .Include(m => m.Genre)
    .AsNoTracking()
    .ToListAsync();
            MovieCustomerViewModel vm = new MovieCustomerViewModel
            {
                Customer = customer,
                Movies = movies
            };

            return View(vm);
        }

        [HttpGet("Details/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            // 1. Récupérer le film depuis SQL Server
            var movie = await _db.Movies
                .Include(m => m.Genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }

            // 2. Récupérer les avis depuis MongoDB
            var reviews = await _reviewService.GetByMovieIdAsync(id);

            // 3. Calculer la moyenne des notes
            var averageRating = await _reviewService.GetAverageRatingAsync(id);

            // 4. Récupérer les clients depuis RentalDbContext
            var customers = await _rentalDb.Customers
                .AsNoTracking()
                .ToListAsync();

            // 5. Regrouper toutes les données dans le ViewModel
            var vm = new MovieDetailsViewModel
            {
                Movie = movie,
                Reviews = reviews,
                AverageRating = averageRating,
                Customers = customers
            };

            return View(vm);
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Genres = new SelectList(
                await _db.Genres.ToListAsync(),
                "Id",
                "Name"
            );

            return View();
        }
        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            ViewBag.Genres = new SelectList(
                await _db.Genres.ToListAsync(),
                "Id",
                "Name",
                movie.GenreId
            );

            return View(movie);
        }
        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Genres = new SelectList(
                    await _db.Genres.ToListAsync(),
                    "Id",
                    "Name",
                    movie.GenreId
                );

                return View(movie);
            }

            _db.Movies.Update(movie);

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }
        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            _db.Movies.Remove(movie);

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        [HttpPost("AddReview")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(
            int MovieId,
            int CustomerId,
            int Rating,
            string? Comment,
            string? TagsInput)
        {
            // Vérifier le film
            var movie = await _db.Movies.FindAsync(MovieId);

            if (movie == null)
            {
                return NotFound();
            }

            // Récupérer le client sélectionné depuis SQL Server
            var customer = await _rentalDb.Customers
                .FirstOrDefaultAsync(c => c.Id == CustomerId);

            if (customer == null || Rating < 1 || Rating > 5)
            {
                return RedirectToAction(nameof(Details),
                    new { id = MovieId });
            }

            // Construire l'avis
            var review = new Review
            {
                MovieId = MovieId,
                CustomerId = customer.Id,
                CustomerName = customer.Name,
                Rating = Rating,
                Comment = Comment,
                Tags = string.IsNullOrWhiteSpace(TagsInput)
                    ? new List<string>()
                    : TagsInput.Split(',')
                        .Select(tag => tag.Trim())
                        .Where(tag => !string.IsNullOrWhiteSpace(tag))
                        .ToList(),
                CreatedAt = DateTime.UtcNow
            };

            // Insérer l'avis dans MongoDB
            await _reviewService.CreateAsync(review);

            return RedirectToAction(nameof(Details),
                new { id = MovieId });
        }


        // Enregistrer le film

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Genres = new SelectList(
                    await _db.Genres.ToListAsync(),
                    "Id",
                    "Name",
                    movie.GenreId
                );

                return View(movie);
            }

            // Disponibilité automatique
            movie.IsAvailable = true;

            _db.Movies.Add(movie);

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
