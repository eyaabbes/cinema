
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalController(
            IRentalService rentalService,
            UserManager<ApplicationUser> userManager)
        {
            _rentalService = rentalService;
            _userManager = userManager;
        }

        // Mes locations : accessible uniquement aux utilisateurs connectés
        public async Task<IActionResult> MesLocations()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            if (user.CustomerId == null)
            {
                return NotFound("Aucun client associé à ce compte.");
            }

            var rentals = await _rentalService
                .GetRentalHistoryAsync(user.CustomerId.Value);

            return View(rentals);
        }
    }
}
