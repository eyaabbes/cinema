
using ASPCoreFirstApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Controllers
{
    [Route("Customer")]
    public class CustomerController : Controller
    {
        private readonly RentalDbContext _db;

        public CustomerController(RentalDbContext db)
        {
            _db = db;
        }

        private async Task LoadMembershipsAsync()
        {
            ViewBag.Memberships = await _db.MembershipTypes
                .AsNoTracking()
                .OrderBy(m => m.Name)
                .Select(m => new SelectListItem
                {
                    Text = m.Name,
                    Value = m.Id.ToString()
                })
                .ToListAsync();
        }

        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var customers = await _db.Customers
                .AsNoTracking()
                .Include(c => c.MembershipType)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(customers);
        }

        [HttpGet("IndexSelect")]
        public async Task<IActionResult> IndexSelect()
        {
            var customers = await _db.Customers
                .AsNoTracking()
                .Select(c => new CustomerViewModel
                {
                    Name = c.Name,
                    Email = c.Email,
                    MembershipName = c.MembershipType == null
                        ? "Aucun"
                        : c.MembershipType.Name,
                    DiscountPercent = c.MembershipType == null
                        ? 0
                        : c.MembershipType.DiscountPercent
                })
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View("IndexSelect", customers);
        }

        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _db.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return NotFound();

            return Content(customer.Name);
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            await LoadMembershipsAsync();
            return View(new CustomerCreateViewModel());
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerCreateViewModel input)
        {
            var membershipExists = await _db.MembershipTypes
                .AnyAsync(m => m.Id == input.MembershipTypeId);

            if (!membershipExists)
            {
                ModelState.AddModelError(
                    nameof(input.MembershipTypeId),
                    "Le type d'abonnement sélectionné n'existe pas.");
            }

            if (!ModelState.IsValid)
            {
                await LoadMembershipsAsync();
                return View(input);
            }

            var customer = new Customer
            {
                Name = input.Name.Trim(),
                Email = string.IsNullOrWhiteSpace(input.Email)
                    ? null
                    : input.Email.Trim(),
                MembershipTypeId = input.MembershipTypeId
            };

            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
