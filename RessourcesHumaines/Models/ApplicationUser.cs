using Microsoft.AspNetCore.Identity;

namespace RessourcesHumaines.Models
{
    // Table Utilisateur (Identity) : le mot de passe est haché par ASP.NET Core Identity
    public class ApplicationUser : IdentityUser
    {
        // Lien Utilisateur 1 → 1 Employé (null pour le compte administrateur RH)
        public int? EmployeId { get; set; }
        public Employe? Employe { get; set; }
    }
}
