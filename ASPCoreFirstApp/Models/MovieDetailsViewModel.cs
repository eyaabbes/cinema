
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Models
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; }

        public List<Review> Reviews { get; set; } = new();

        public double AverageRating { get; set; }
        public List<Customer> Customers { get; set; } = new();

    }
}
