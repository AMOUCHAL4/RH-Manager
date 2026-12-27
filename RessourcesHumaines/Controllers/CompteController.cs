using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models;
using RessourcesHumaines.ViewModels;

namespace RessourcesHumaines.Controllers
{
    public class CompteController : BaseController
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public CompteController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Connexion(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new ConnexionViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Connexion(ConnexionViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var resultat = await _signInManager.PasswordSignInAsync(model.Email, model.MotDePasse, model.SeSouvenir, lockoutOnFailure: true);

            if (resultat.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null && await _userManager.IsInRoleAsync(user, Roles.AdminRH))
                    return RedirectToAction("Index", "Dashboard");
                return RedirectToAction("Index", "MonEspace");
            }

            if (resultat.IsLockedOut)
                ModelState.AddModelError(string.Empty, "Compte temporairement verrouillé après plusieurs tentatives. Réessayez dans 5 minutes.");
            else
                ModelState.AddModelError(string.Empty, "E-mail ou mot de passe incorrect.");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deconnexion()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Connexion));
        }

        [AllowAnonymous]
        public IActionResult AccesRefuse() => View();
    }
}
