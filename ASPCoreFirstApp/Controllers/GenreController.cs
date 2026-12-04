
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace ASPCoreFirstApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GenreController : Controller
    {
        private readonly ApplicationDbContext _db;

        public GenreController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Afficher la liste des genres
        public async Task<IActionResult> Index()
        {
            var genres = await _db.Genres
                .AsNoTracking()
                .ToListAsync();

            return View(genres);
        }

        // Afficher le formulaire
        public IActionResult Create()
        {
            return View();
        }

        // Recevoir les données du formulaire
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid)
                return View(genre);

            _db.Genres.Add(genre);

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
