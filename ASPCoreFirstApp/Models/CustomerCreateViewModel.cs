using System.ComponentModel.DataAnnotations;

namespace ASPCoreFirstApp.Models
{
    public class CustomerCreateViewModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        public string Name { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Veuillez saisir une adresse e-mail valide.")]
        public string? Email { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Veuillez choisir un abonnement.")]
        public int MembershipTypeId { get; set; }
    }
}
