using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Data
{
    public class AppIdentityDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public AppIdentityDbContext(
            DbContextOptions<AppIdentityDbContext> options)
            : base(options)
        {
        }
    }


}