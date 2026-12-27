using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RessourcesHumaines.Data;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models;

namespace RessourcesHumaines.Controllers
{
    [Authorize(Roles = Roles.AdminRH)]
    public class DepartementsController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public DepartementsController(ApplicationDbContext context) => _context = context;

        // GET: Departements
        public async Task<IActionResult> Index()
        {
            var departements = await _context.Departements
                .Include(d => d.Employes)
                .OrderBy(d => d.Nom)
                .ToListAsync();
            return View(departements);
        }

        // GET: Departements/Details/5 — affiche les employés du département
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var departement = await _context.Departements
                .Include(d => d.Employes.OrderBy(e => e.Nom))
                .FirstOrDefaultAsync(d => d.Id == id);

            if (departement == null) return NotFound();
            return View(departement);
        }

        // GET: Departements/Create
        public IActionResult Create() => View(new Departement());

        // POST: Departements/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Description")] Departement departement)
        {
            if (await _context.Departements.AnyAsync(d => d.Nom == departement.Nom))
                ModelState.AddModelError(nameof(Departement.Nom), "Un département porte déjà ce nom.");

            if (!ModelState.IsValid) return View(departement);

            _context.Add(departement);
            await _context.SaveChangesAsync();
            Succes($"Le département « {departement.Nom} » a été créé.");
            return RedirectToAction(nameof(Index));
        }

        // GET: Departements/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var departement = await _context.Departements.FindAsync(id);
            if (departement == null) return NotFound();
            return View(departement);
        }

        // POST: Departements/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Description")] Departement departement)
        {
            if (id != departement.Id) return NotFound();

            if (await _context.Departements.AnyAsync(d => d.Nom == departement.Nom && d.Id != id))
                ModelState.AddModelError(nameof(Departement.Nom), "Un département porte déjà ce nom.");

            if (!ModelState.IsValid) return View(departement);

            try
            {
                _context.Update(departement);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Departements.AnyAsync(d => d.Id == id)) return NotFound();
                throw;
            }

            Succes($"Le département « {departement.Nom} » a été modifié.");
            return RedirectToAction(nameof(Index));
        }

        // GET: Departements/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var departement = await _context.Departements
                .Include(d => d.Employes)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (departement == null) return NotFound();
            return View(departement);
        }

        // POST: Departements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departement = await _context.Departements
                .Include(d => d.Employes)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (departement == null) return NotFound();

            if (departement.Employes.Any())
            {
                Erreur("Impossible de supprimer un département qui contient encore des employés. Réaffectez-les d'abord.");
                return RedirectToAction(nameof(Delete), new { id });
            }

            _context.Departements.Remove(departement);
            await _context.SaveChangesAsync();
            Succes($"Le département « {departement.Nom} » a été supprimé.");
            return RedirectToAction(nameof(Index));
        }
    }
}
