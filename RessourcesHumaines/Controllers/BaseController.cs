using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RessourcesHumaines.Models;

namespace RessourcesHumaines.Controllers
{
    // Contrôleur de base : messages de notification et récupération de l'employé connecté
    public abstract class BaseController : Controller
    {
        protected void Succes(string message) => TempData["Succes"] = message;
        protected void Erreur(string message) => TempData["Erreur"] = message;

        protected static async Task<int?> EmployeConnecteIdAsync(UserManager<ApplicationUser> userManager, System.Security.Claims.ClaimsPrincipal user)
        {
            var utilisateur = await userManager.GetUserAsync(user);
            return utilisateur?.EmployeId;
        }
    }
}
