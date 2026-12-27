using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RessourcesHumaines.Data;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models;
using RessourcesHumaines.Services;
using RessourcesHumaines.ViewModels;

namespace RessourcesHumaines.Controllers
{
    [Authorize(Roles = Roles.AdminRH)]
    public class EmployesController : BaseController
    {
        private const int TaillePage = 8;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFichierService _fichiers;

        public EmployesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IFichierService fichiers)
        {
            _context = context;
            _userManager = userManager;
            _fichiers = fichiers;
        }

        // GET: Employes?recherche=...&departementId=...&page=...
        public async Task<IActionResult> Index(string? recherche, int? departementId, int page = 1)
        {
            // Requête LINQ construite progressivement puis exécutée en SQL par EF Core
            var requete = _context.Employes
                .Include(e => e.Departement)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                var terme = recherche.Trim();
                requete = requete.Where(e => e.Nom.Contains(terme) || e.Prenom.Contains(terme));
            }

            if (departementId.HasValue)
                requete = requete.Where(e => e.DepartementId == departementId.Value);

            requete = requete.OrderBy(e => e.Nom).ThenBy(e => e.Prenom);

            var model = new EmployeIndexViewModel
            {
                Employes = await ListePaginee<Employe>.CreerAsync(requete, page, TaillePage),
                Recherche = recherche,
                DepartementId = departementId,
                Departements = new SelectList(await _context.Departements.OrderBy(d => d.Nom).ToListAsync(), "Id", "Nom", departementId)
            };

            return View(model);
        }

        // GET: Employes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var employe = await _context.Employes
                .Include(e => e.Departement)
                .Include(e => e.Conges.OrderByDescending(c => c.DateDebut))
                .Include(e => e.Documents)
                .Include(e => e.DemandesAttestation.OrderByDescending(d => d.DateDemande))
                .AsSplitQuery()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employe == null) return NotFound();
            return View(employe);
        }

        // GET: Employes/Create
        public async Task<IActionResult> Create()
        {
            await ChargerDepartementsAsync();
            return View(new Employe());
        }

        // POST: Employes/Create — crée aussi le compte de connexion de l'employé
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Prenom,Email,Telephone,Poste,Salaire,DateEmbauche,DepartementId")] Employe employe)
        {
            await VerifierEmailUniqueAsync(employe.Email, null);

            if (!ModelState.IsValid)
            {
                await ChargerDepartementsAsync(employe.DepartementId);
                return View(employe);
            }

            _context.Add(employe);
            await _context.SaveChangesAsync();

            var user = new ApplicationUser { UserName = employe.Email, Email = employe.Email, EmailConfirmed = true, EmployeId = employe.Id };
            var res = await _userManager.CreateAsync(user, DbSeeder.MotDePasseEmploye);
            if (res.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, Roles.Employe);
                Succes($"{employe.NomComplet} a été ajouté(e). Compte créé : {employe.Email} / mot de passe {DbSeeder.MotDePasseEmploye}");
            }
            else
            {
                Erreur("Employé ajouté, mais le compte de connexion n'a pas pu être créé : " +
                       string.Join(" ", res.Errors.Select(e => e.Description)));
            }

            return RedirectToAction(nameof(Details), new { id = employe.Id });
        }

        // GET: Employes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var employe = await _context.Employes.FindAsync(id);
            if (employe == null) return NotFound();
            await ChargerDepartementsAsync(employe.DepartementId);
            return View(employe);
        }

        // POST: Employes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,Email,Telephone,Poste,Salaire,DateEmbauche,DepartementId")] Employe employe)
        {
            if (id != employe.Id) return NotFound();

            await VerifierEmailUniqueAsync(employe.Email, id);

            if (!ModelState.IsValid)
            {
                await ChargerDepartementsAsync(employe.DepartementId);
                return View(employe);
            }

            var ancienEmail = await _context.Employes.Where(e => e.Id == id).Select(e => e.Email).FirstOrDefaultAsync();
            if (ancienEmail == null) return NotFound();

            _context.Update(employe);
            await _context.SaveChangesAsync();

            // Synchronise l'e-mail du compte de connexion
            if (!string.Equals(ancienEmail, employe.Email, StringComparison.OrdinalIgnoreCase))
            {
                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.EmployeId == id);
                if (user != null)
                {
                    user.Email = employe.Email;
                    user.UserName = employe.Email;
                    await _userManager.UpdateAsync(user);
                }
            }

            Succes($"Les informations de {employe.NomComplet} ont été mises à jour.");
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Employes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var employe = await _context.Employes
                .Include(e => e.Departement)
                .Include(e => e.Conges)
                .Include(e => e.Documents)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (employe == null) return NotFound();
            return View(employe);
        }

        // POST: Employes/Delete/5 — supprime l'employé, son compte, ses congés, documents et attestations
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employe = await _context.Employes
                .Include(e => e.Documents)
                .Include(e => e.DemandesAttestation)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (employe == null) return NotFound();

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.EmployeId == id);
            if (user != null) await _userManager.DeleteAsync(user);

            foreach (var doc in employe.Documents) _fichiers.Supprimer(doc.Chemin);
            foreach (var att in employe.DemandesAttestation) _fichiers.Supprimer(att.CheminPdf);

            _context.Employes.Remove(employe);
            await _context.SaveChangesAsync();

            Succes($"{employe.NomComplet} a été supprimé(e).");
            return RedirectToAction(nameof(Index));
        }

        private async Task ChargerDepartementsAsync(int? selection = null)
        {
            ViewBag.DepartementId = new SelectList(
                await _context.Departements.OrderBy(d => d.Nom).ToListAsync(), "Id", "Nom", selection);
        }

        private async Task VerifierEmailUniqueAsync(string email, int? idExclu)
        {
            if (string.IsNullOrWhiteSpace(email)) return;

            var existeEmploye = await _context.Employes.AnyAsync(e => e.Email == email && e.Id != idExclu);
            var existeCompte = await _userManager.Users.AnyAsync(u => u.Email == email && (idExclu == null || u.EmployeId != idExclu));
            if (existeEmploye || existeCompte)
                ModelState.AddModelError(nameof(Employe.Email), "Cette adresse e-mail est déjà utilisée.");
        }
    }
}
