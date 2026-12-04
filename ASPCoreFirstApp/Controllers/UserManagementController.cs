using ASPCoreFirstApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserManagementController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserManagementController(
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users
                .Select(u => new UserViewModel
                {
                    Email = u.Email!,
                    City = u.City
                })
                .ToListAsync();

            return View(users);
        }
    }

    public class UserViewModel
    {
        public string Email { get; set; } = "";
        public string City { get; set; } = "";
    }
}