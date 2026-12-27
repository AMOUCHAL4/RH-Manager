using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models;

namespace RessourcesHumaines.Controllers
{
    public class HomeController : Controller
    {
        // Redirige chaque utilisateur vers son espace selon son rôle
        public IActionResult Index()
        {
            if (User.IsInRole(Roles.AdminRH)) return RedirectToAction("Index", "Dashboard");
            return RedirectToAction("Index", "MonEspace");
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
