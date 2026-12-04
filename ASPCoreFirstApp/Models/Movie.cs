
using System.ComponentModel.DataAnnotations;

namespace ASPCoreFirstApp.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du film est obligatoire.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Le nom doit contenir entre 2 et 100 caractères.")]
        public string Name { get; set; } = string.Empty;

        // Foreign Key
        public int GenreId { get; set; }

        // Navigation property
        public Genre? Genre { get; set; }

        public bool IsAvailable { get; set; }

    }
}
