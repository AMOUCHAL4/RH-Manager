using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RessourcesHumaines.Data;
using RessourcesHumaines.Helpers;
using RessourcesHumaines.Models;
using RessourcesHumaines.Models.Enums;
using RessourcesHumaines.Services;

namespace RessourcesHumaines.Controllers
{
    public class AttestationsController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFichierService _fichiers;
        private readonly IAttestationPdfService _pdf;

        public AttestationsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager,
            IFichierService fichiers, IAttestationPdfService pdf)
        {
            _context = context;
            _userManager = userManager;
            _fichiers = fichiers;
            _pdf = pdf;
        }

        // ===================== Espace Administrateur RH =====================

        // GET: Attestations
        [Authorize(Roles = Roles.AdminRH)]
        public async Task<IActionResult> Index(bool tous = false)
        {
            var requete = _context.DemandesAttestation
                .Include(d => d.Employe).ThenInclude(e => e!.Departement)
                .AsNoTracking()
                .AsQueryable();

            if (!tous) requete = requete.Where(d => d.Statut == StatutDemande.EnAttente);

            ViewBag.Tous = tous;
            ViewBag.NbEnAttente = await _context.DemandesAttestation.CountAsync(d => d.Statut == StatutDemande.EnAttente);

            return View(await requete.OrderBy(d => d.Statut).ThenByDescending(d => d.DateDemande).ToListAsync());
        }

        // POST: Attestations/Valider/5 — valide la demande et génère automatiquement le PDF
        [Authorize(Roles = Roles.AdminRH)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Valider(int id)
        {
            var demande = await _context.DemandesAttestation
                .Include(d => d.Employe).ThenInclude(e => e!.Departement)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (demande == null || demande.Employe == null) return NotFound();

            if (demande.Statut != StatutDemande.EnAttente)
            {
                Erreur("Cette demande a déjà été traitée.");
                return RedirectToAction(nameof(Index));
            }

            var pdf = _pdf.Generer(demande, demande.Employe);
            var nomFichier = $"attestation-{demande.Type.ToString().ToLower()}-{demande.Id}.pdf";
            demande.CheminPdf = await _fichiers.EnregistrerOctetsAsync(pdf, "attestations", nomFichier);
            demande.Statut = StatutDemande.Validee;
            demande.DateTraitement = DateTime.Now;
            await _context.SaveChangesAsync();

            Succes($"{demande.Type.Libelle()} de {demande.Employe.NomComplet} validée et générée en PDF.");
            return RedirectToAction(nameof(Index));
        }

        // POST: Attestations/Refuser/5
        [Authorize(Roles = Roles.AdminRH)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refuser(int id)
        {
            var demande = await _context.DemandesAttestation.Include(d => d.Employe).FirstOrDefaultAsync(d => d.Id == id);
            if (demande == null) return NotFound();

            if (demande.Statut == StatutDemande.EnAttente)
            {
                demande.Statut = StatutDemande.Refusee;
                demande.DateTraitement = DateTime.Now;
                await _context.SaveChangesAsync();
                Succes($"La demande de {demande.Employe?.NomComplet} a été refusée.");
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Attestations/Apercu/5 — aperçu du PDF (admin uniquement, avant ou après validation)
        [Authorize(Roles = Roles.AdminRH)]
        public async Task<IActionResult> Apercu(int id)
        {
            var demande = await _context.DemandesAttestation
                .Include(d => d.Employe).ThenInclude(e => e!.Departement)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (demande?.Employe == null) return NotFound();
            return File(_pdf.Generer(demande, demande.Employe), "application/pdf");
        }

        // ===================== Espace Employé =====================

        // GET: Attestations/MesAttestations
        [Authorize(Roles = Roles.Employe)]
        public async Task<IActionResult> MesAttestations()
        {
            var employeId = await EmployeConnecteIdAsync(_userManager, User);
            if (employeId == null) return Forbid();

            var demandes = await _context.DemandesAttestation
                .Where(d => d.EmployeId == employeId)
                .OrderByDescending(d => d.DateDemande)
                .AsNoTracking()
                .ToListAsync();
            return View(demandes);
        }

        // POST: Attestations/Demander
        [Authorize(Roles = Roles.Employe)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Demander(TypeAttestation type)
        {
            var employeId = await EmployeConnecteIdAsync(_userManager, User);
            if (employeId == null) return Forbid();

            if (!Enum.IsDefined(typeof(TypeAttestation), type))
            {
                Erreur("Type d'attestation invalide.");
                return RedirectToAction(nameof(MesAttestations));
            }

            var dejaEnAttente = await _context.DemandesAttestation
                .AnyAsync(d => d.EmployeId == employeId && d.Type == type && d.Statut == StatutDemande.EnAttente);
            if (dejaEnAttente)
            {
                Erreur($"Vous avez déjà une demande d'{type.Libelle().ToLower()} en attente.");
                return RedirectToAction(nameof(MesAttestations));
            }

            _context.DemandesAttestation.Add(new DemandeAttestation
            {
                EmployeId = employeId.Value,
                Type = type,
                DateDemande = DateTime.Now,
                Statut = StatutDemande.EnAttente
            });
            await _context.SaveChangesAsync();

            Succes($"Votre demande d'{type.Libelle().ToLower()} a été envoyée au service RH.");
            return RedirectToAction(nameof(MesAttestations));
        }

        // ===================== Téléchargement (employé propriétaire ou admin) =====================

        // GET: Attestations/Telecharger/5
        public async Task<IActionResult> Telecharger(int id)
        {
            var demande = await _context.DemandesAttestation.Include(d => d.Employe).FirstOrDefaultAsync(d => d.Id == id);
            if (demande == null || demande.Statut != StatutDemande.Validee || !_fichiers.Existe(demande.CheminPdf))
                return NotFound();

            if (!User.IsInRole(Roles.AdminRH))
            {
                var employeId = await EmployeConnecteIdAsync(_userManager, User);
                if (employeId != demande.EmployeId) return Forbid();
            }

            var nom = $"{demande.Type.Libelle()} - {demande.Employe?.NomComplet}.pdf";
            var flux = System.IO.File.OpenRead(_fichiers.CheminAbsolu(demande.CheminPdf!));
            return File(flux, "application/pdf", nom);
        }
    }
}
