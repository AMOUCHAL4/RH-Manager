using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RessourcesHumaines.Data;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models;
using RessourcesHumaines.Services;
using RessourcesHumaines.ViewModels;

namespace RessourcesHumaines.Controllers
{
    // Dossier numérique de l'employé : CIN, diplômes, contrat, CV
    [Authorize(Roles = Roles.AdminRH)]
    public class DocumentsController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IFichierService _fichiers;

        public DocumentsController(ApplicationDbContext context, IFichierService fichiers)
        {
            _context = context;
            _fichiers = fichiers;
        }

        // GET: Documents/Dossier/5
        public async Task<IActionResult> Dossier(int id)
        {
            var model = await ChargerDossierAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }

        // POST: Documents/Ajouter — upload d'un fichier (IFormFile)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> Ajouter(int employeId, DossierViewModel saisie)
        {
            var employe = await _context.Employes.FindAsync(employeId);
            if (employe == null) return NotFound();

            var erreur = _fichiers.Valider(saisie.Fichier);
            if (erreur != null)
            {
                Erreur(erreur);
                return RedirectToAction(nameof(Dossier), new { id = employeId });
            }

            var (chemin, taille) = await _fichiers.EnregistrerAsync(saisie.Fichier!, Path.Combine("dossiers", employeId.ToString()));

            _context.Documents.Add(new Document
            {
                EmployeId = employeId,
                Type = saisie.TypeDocument,
                NomFichier = Path.GetFileName(saisie.Fichier!.FileName),
                Chemin = chemin,
                Taille = taille,
                DateAjout = DateTime.Now
            });
            await _context.SaveChangesAsync();

            Succes($"Le document « {Path.GetFileName(saisie.Fichier.FileName)} » a été ajouté au dossier de {employe.NomComplet}.");
            return RedirectToAction(nameof(Dossier), new { id = employeId });
        }

        // GET: Documents/Consulter/5 — ouvre le fichier dans le navigateur
        public async Task<IActionResult> Consulter(int id) => await ServirFichierAsync(id, telechargement: false);

        // GET: Documents/Telecharger/5 — télécharge le fichier
        public async Task<IActionResult> Telecharger(int id) => await ServirFichierAsync(id, telechargement: true);

        private async Task<IActionResult> ServirFichierAsync(int id, bool telechargement)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc == null || !_fichiers.Existe(doc.Chemin)) return NotFound();

            var flux = System.IO.File.OpenRead(_fichiers.CheminAbsolu(doc.Chemin));
            var mime = _fichiers.TypeMime(doc.NomFichier);
            return telechargement ? File(flux, mime, doc.NomFichier) : File(flux, mime);
        }

        // POST: Documents/Supprimer/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Supprimer(int id)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc == null) return NotFound();

            _fichiers.Supprimer(doc.Chemin);
            _context.Documents.Remove(doc);
            await _context.SaveChangesAsync();

            Succes($"Le document « {doc.NomFichier} » a été supprimé.");
            return RedirectToAction(nameof(Dossier), new { id = doc.EmployeId });
        }

        private async Task<DossierViewModel?> ChargerDossierAsync(int employeId)
        {
            var employe = await _context.Employes
                .Include(e => e.Departement)
                .FirstOrDefaultAsync(e => e.Id == employeId);
            if (employe == null) return null;

            return new DossierViewModel
            {
                Employe = employe,
                Documents = await _context.Documents
                    .Where(d => d.EmployeId == employeId)
                    .OrderBy(d => d.Type).ThenByDescending(d => d.DateAjout)
                    .ToListAsync()
            };
        }
    }
}
